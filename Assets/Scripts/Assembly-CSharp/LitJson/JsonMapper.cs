using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;

namespace LitJson
{
	public class JsonMapper
	{
		private static int max_nesting_depth;

		private static IFormatProvider datetime_format;

		private static IDictionary<Type, ExporterFunc> base_exporters_table;

		private static IDictionary<Type, ExporterFunc> custom_exporters_table;

		private static IDictionary<Type, IDictionary<Type, ImporterFunc>> base_importers_table;

		private static IDictionary<Type, IDictionary<Type, ImporterFunc>> custom_importers_table;

		private static IDictionary<Type, ArrayMetadata> array_metadata;

		private static readonly object array_metadata_lock;

		private static IDictionary<Type, IDictionary<Type, MethodInfo>> conv_ops;

		private static readonly object conv_ops_lock;

		private static IDictionary<Type, ObjectMetadata> object_metadata;

		private static readonly object object_metadata_lock;

		private static IDictionary<Type, IList<PropertyMetadata>> type_properties;

		private static readonly object type_properties_lock;

		private static JsonWriter static_writer;

		private static readonly object static_writer_lock;

		// 0xeb0fc
		static JsonMapper()
		{
			array_metadata_lock = new object();
			conv_ops_lock = new object();
			object_metadata_lock = new object();
			type_properties_lock = new object();
			static_writer_lock = new object();
			max_nesting_depth = 100;
			array_metadata = new Dictionary<Type, ArrayMetadata>();
			conv_ops = new Dictionary<Type, IDictionary<Type, MethodInfo>>();
			object_metadata = new Dictionary<Type, ObjectMetadata>();
			type_properties = new Dictionary<Type, IList<PropertyMetadata>>();
			static_writer = new JsonWriter();
			datetime_format = DateTimeFormatInfo.InvariantInfo;
			base_exporters_table = new Dictionary<Type, ExporterFunc>();
			custom_exporters_table = new Dictionary<Type, ExporterFunc>();
			base_importers_table = new Dictionary<Type, IDictionary<Type, ImporterFunc>>();
			custom_importers_table = new Dictionary<Type, IDictionary<Type, ImporterFunc>>();
			RegisterBaseExporters();
			RegisterBaseImporters();
		}

		// 0xeb414
		private static void AddArrayMetadata(Type type)
		{
			if (array_metadata.ContainsKey(type))
			{
				return;
			}
			ArrayMetadata data = default(ArrayMetadata);
			data.IsArray = type.IsArray;
			if (type.GetInterface("System.Collections.IList") != null)
			{
				data.IsList = true;
			}
			PropertyInfo[] properties = type.GetProperties();
			for (int i = 0; i < properties.Length; i++)
			{
				PropertyInfo p_info = properties[i];
				if (!(p_info.Name != "Item"))
				{
					ParameterInfo[] parameters = p_info.GetIndexParameters();
					if (parameters.Length == 1 && parameters[0].ParameterType == typeof(int))
					{
						data.ElementType = p_info.PropertyType;
					}
				}
			}
			lock (array_metadata_lock)
			{
				array_metadata.Add(type, data);
			}
		}

		// 0xeb6a4
		private static void AddObjectMetadata(Type type)
		{
			if (object_metadata.ContainsKey(type))
			{
				return;
			}
			ObjectMetadata data = default(ObjectMetadata);
			if (type.GetInterface("System.Collections.IDictionary") != null)
			{
				data.IsDictionary = true;
			}
			data.Properties = new Dictionary<string, PropertyMetadata>();
			PropertyInfo[] properties = type.GetProperties();
			for (int i = 0; i < properties.Length; i++)
			{
				PropertyInfo p_info = properties[i];
				if (p_info.Name == "Item")
				{
					ParameterInfo[] parameters = p_info.GetIndexParameters();
					if (parameters.Length == 1 && parameters[0].ParameterType == typeof(string))
					{
						data.ElementType = p_info.PropertyType;
					}
				}
				else
				{
					PropertyMetadata p_data = default(PropertyMetadata);
					p_data.Info = p_info;
					p_data.Type = p_info.PropertyType;
					data.Properties.Add(p_info.Name, p_data);
				}
			}
			FieldInfo[] fields = type.GetFields();
			for (int j = 0; j < fields.Length; j++)
			{
				FieldInfo f_info = fields[j];
				PropertyMetadata p_data2 = default(PropertyMetadata);
				p_data2.Info = f_info;
				p_data2.IsField = true;
				p_data2.Type = f_info.FieldType;
				data.Properties.Add(f_info.Name, p_data2);
			}
			lock (object_metadata_lock)
			{
				object_metadata.Add(type, data);
			}
		}

		// 0xebb4c
		private static void AddTypeProperties(Type type)
		{
			if (type_properties.ContainsKey(type))
			{
				return;
			}
			IList<PropertyMetadata> props = new List<PropertyMetadata>();
			PropertyInfo[] properties = type.GetProperties();
			for (int i = 0; i < properties.Length; i++)
			{
				PropertyInfo p_info = properties[i];
				if (!(p_info.Name == "Item"))
				{
					PropertyMetadata p_data = default(PropertyMetadata);
					p_data.Info = p_info;
					p_data.IsField = false;
					props.Add(p_data);
				}
			}
			FieldInfo[] fields = type.GetFields();
			for (int j = 0; j < fields.Length; j++)
			{
				FieldInfo f_info = fields[j];
				PropertyMetadata p_data2 = default(PropertyMetadata);
				p_data2.Info = f_info;
				p_data2.IsField = true;
				props.Add(p_data2);
			}
			lock (type_properties_lock)
			{
				type_properties.Add(type, props);
			}
		}

		// 0xebe8c
		private static MethodInfo GetConvOp(Type t1, Type t2)
		{
			lock (conv_ops_lock)
			{
				if (!conv_ops.ContainsKey(t1))
				{
					conv_ops.Add(t1, new Dictionary<Type, MethodInfo>());
				}
			}
			if (conv_ops[t1].ContainsKey(t2))
			{
				return conv_ops[t1][t2];
			}
			MethodInfo op = t1.GetMethod("op_Implicit", new Type[1] { t2 });
			lock (conv_ops_lock)
			{
				try
				{
					conv_ops[t1].Add(t2, op);
				}
				catch (ArgumentException)
				{
					return conv_ops[t1][t2];
				}
			}
			return op;
		}

		// 0xec260
		private static object ReadValue(Type inst_type, JsonReader reader)
		{
			reader.Read();
			if (reader.Token == JsonToken.ArrayEnd)
			{
				return null;
			}
			if (reader.Token == JsonToken.Null)
			{
				if (!inst_type.IsClass)
				{
					throw new JsonException(string.Format("Can't assign null to an instance of type {0}", inst_type));
				}
				return null;
			}
			if (reader.Token == JsonToken.Double || reader.Token == JsonToken.Int || reader.Token == JsonToken.Long || reader.Token == JsonToken.String || reader.Token == JsonToken.Boolean)
			{
				Type json_type = reader.Value.GetType();
				if (inst_type.IsAssignableFrom(json_type))
				{
					return reader.Value;
				}
				if (custom_importers_table.ContainsKey(json_type) && custom_importers_table[json_type].ContainsKey(inst_type))
				{
					ImporterFunc importer = custom_importers_table[json_type][inst_type];
					return importer(reader.Value);
				}
				if (base_importers_table.ContainsKey(json_type) && base_importers_table[json_type].ContainsKey(inst_type))
				{
					ImporterFunc importer2 = base_importers_table[json_type][inst_type];
					return importer2(reader.Value);
				}
				MethodInfo conv_op = GetConvOp(inst_type, json_type);
				if (conv_op != null)
				{
					return conv_op.Invoke(null, new object[1] { reader.Value });
				}
				throw new JsonException(string.Format("Can't assign value '{0}' (type {1}) to type {2}", reader.Value, json_type, inst_type));
			}
			object instance = null;
			if (reader.Token == JsonToken.ArrayStart)
			{
				AddArrayMetadata(inst_type);
				ArrayMetadata t_data = array_metadata[inst_type];
				if (!t_data.IsArray && !t_data.IsList)
				{
					throw new JsonException(string.Format("Type {0} can't act as an array", inst_type));
				}
				IList list;
				Type elem_type;
				if (!t_data.IsArray)
				{
					list = (IList)Activator.CreateInstance(inst_type);
					elem_type = t_data.ElementType;
				}
				else
				{
					list = new ArrayList();
					elem_type = inst_type.GetElementType();
				}
				while (true)
				{
					object item = ReadValue(elem_type, reader);
					if (reader.Token == JsonToken.ArrayEnd)
					{
						break;
					}
					list.Add(item);
				}
				if (t_data.IsArray)
				{
					int n = list.Count;
					instance = Array.CreateInstance(elem_type, n);
					for (int i = 0; i < n; i++)
					{
						((Array)instance).SetValue(list[i], i);
					}
				}
				else
				{
					instance = list;
				}
			}
			else if (reader.Token == JsonToken.ObjectStart)
			{
				AddObjectMetadata(inst_type);
				ObjectMetadata t_data2 = object_metadata[inst_type];
				instance = Activator.CreateInstance(inst_type);
				while (true)
				{
					reader.Read();
					if (reader.Token == JsonToken.ObjectEnd)
					{
						break;
					}
					string property = (string)reader.Value;
					if (t_data2.Properties.ContainsKey(property))
					{
						PropertyMetadata prop_data = t_data2.Properties[property];
						if (prop_data.IsField)
						{
							((FieldInfo)prop_data.Info).SetValue(instance, ReadValue(prop_data.Type, reader));
						}
						else
						{
							PropertyInfo p_info = (PropertyInfo)prop_data.Info;
							p_info.SetValue(instance, ReadValue(prop_data.Type, reader), null);
						}
					}
					else
					{
						if (!t_data2.IsDictionary)
						{
							throw new JsonException(string.Format("The type {0} doesn't have the property '{1}'", inst_type, property));
						}
						((IDictionary)instance).Add(property, ReadValue(t_data2.ElementType, reader));
					}
				}
			}
			return instance;
		}

		// 0xeceb4
		private static IJsonWrapper ReadValue(WrapperFactory factory, JsonReader reader)
		{
			reader.Read();
			if (reader.Token == JsonToken.ArrayEnd || reader.Token == JsonToken.Null)
			{
				return null;
			}
			IJsonWrapper instance = factory();
			if (reader.Token == JsonToken.String)
			{
				instance.SetString((string)reader.Value);
				return instance;
			}
			if (reader.Token == JsonToken.Double)
			{
				instance.SetDouble((double)reader.Value);
				return instance;
			}
			if (reader.Token == JsonToken.Int)
			{
				instance.SetInt((int)reader.Value);
				return instance;
			}
			if (reader.Token == JsonToken.Long)
			{
				instance.SetLong((long)reader.Value);
				return instance;
			}
			if (reader.Token == JsonToken.Boolean)
			{
				instance.SetBoolean((bool)reader.Value);
				return instance;
			}
			if (reader.Token == JsonToken.ArrayStart)
			{
				while (true)
				{
					IJsonWrapper item = ReadValue(factory, reader);
					instance.Add(item);
					if (reader.Token == JsonToken.ArrayEnd)
					{
						break;
					}
				}
			}
			else if (reader.Token == JsonToken.ObjectStart)
			{
				while (true)
				{
					reader.Read();
					if (reader.Token == JsonToken.ObjectEnd)
					{
						break;
					}
					string property = (string)reader.Value;
					instance[property] = ReadValue(factory, reader);
				}
			}
			return instance;
		}

		// 0xed304
		private static void RegisterBaseExporters()
		{
			// 0xf0468
			base_exporters_table[typeof(byte)] = delegate(object obj, JsonWriter writer)
			{
				writer.Write((int)(byte)obj);
			};
			// 0xf04ec
			base_exporters_table[typeof(char)] = delegate(object obj, JsonWriter writer)
			{
				writer.Write(Convert.ToString((char)obj));
			};
			// 0xf0578
			base_exporters_table[typeof(DateTime)] = delegate(object obj, JsonWriter writer)
			{
				writer.Write(Convert.ToString((DateTime)obj, datetime_format));
			};
			// 0xf0640
			base_exporters_table[typeof(decimal)] = delegate(object obj, JsonWriter writer)
			{
				writer.Write((decimal)obj);
			};
			// 0xf06f8
			base_exporters_table[typeof(sbyte)] = delegate(object obj, JsonWriter writer)
			{
				writer.Write((int)(sbyte)obj);
			};
			// 0xf077c
			base_exporters_table[typeof(short)] = delegate(object obj, JsonWriter writer)
			{
				writer.Write((int)(short)obj);
			};
			// 0xf0800
			base_exporters_table[typeof(ushort)] = delegate(object obj, JsonWriter writer)
			{
				writer.Write((int)(ushort)obj);
			};
			// 0xf0884
			base_exporters_table[typeof(uint)] = delegate(object obj, JsonWriter writer)
			{
				writer.Write((ulong)(uint)obj);
			};
			// 0xf0910
			base_exporters_table[typeof(ulong)] = delegate(object obj, JsonWriter writer)
			{
				writer.Write((ulong)obj);
			};
		}

		// 0xedb34
		private static void RegisterBaseImporters()
		{
			// 0xf0994
			ImporterFunc importer = (object input) => Convert.ToByte((int)input);
			RegisterImporter(base_importers_table, typeof(int), typeof(byte), importer);
			// 0xf0a2c
			importer = (object input) => Convert.ToChar((string)input);
			RegisterImporter(base_importers_table, typeof(string), typeof(char), importer);
			// 0xf0ac8
			importer = (object input) => Convert.ToDateTime((string)input, datetime_format);
			RegisterImporter(base_importers_table, typeof(string), typeof(DateTime), importer);
			// 0xf0b90
			importer = (object input) => Convert.ToDecimal((double)input);
			RegisterImporter(base_importers_table, typeof(double), typeof(decimal), importer);
			// 0xf0c50
			importer = (object input) => Convert.ToSByte((int)input);
			RegisterImporter(base_importers_table, typeof(int), typeof(sbyte), importer);
			// 0xf0ce8
			importer = (object input) => Convert.ToInt16((int)input);
			RegisterImporter(base_importers_table, typeof(int), typeof(short), importer);
			// 0xf0d80
			importer = (object input) => Convert.ToUInt16((int)input);
			RegisterImporter(base_importers_table, typeof(int), typeof(ushort), importer);
			// 0xf0e18
			importer = (object input) => Convert.ToUInt32((int)input);
			RegisterImporter(base_importers_table, typeof(int), typeof(uint), importer);
			// 0xf0eb0
			importer = (object input) => Convert.ToUInt32((long)input);
			RegisterImporter(base_importers_table, typeof(long), typeof(uint), importer);
			// 0xf0f4c
			importer = (object input) => Convert.ToUInt64((int)input);
			RegisterImporter(base_importers_table, typeof(int), typeof(ulong), importer);
		}

		// 0xee358
		private static void RegisterImporter(IDictionary<Type, IDictionary<Type, ImporterFunc>> table, Type json_type, Type value_type, ImporterFunc importer)
		{
			if (!table.ContainsKey(json_type))
			{
				table.Add(json_type, new Dictionary<Type, ImporterFunc>());
			}
			table[json_type][value_type] = importer;
		}

		// 0xee45c
		private static void WriteValue(object obj, JsonWriter writer, bool writer_is_private, int depth)
		{
			if (depth > max_nesting_depth)
			{
				throw new JsonException(string.Format("Max allowed object depth reached while trying to export from type {0}", obj.GetType()));
			}
			if (obj == null)
			{
				writer.Write((string)null);
				return;
			}
			if (obj is IJsonWrapper)
			{
				if (writer_is_private)
				{
					writer.TextWriter.Write(((IJsonWrapper)obj).ToJson());
				}
				else
				{
					((IJsonWrapper)obj).ToJson(writer);
				}
				return;
			}
			if (obj is string)
			{
				writer.Write((string)obj);
				return;
			}
			if (obj is double)
			{
				writer.Write((double)obj);
				return;
			}
			if (obj is int)
			{
				writer.Write((int)obj);
				return;
			}
			if (obj is bool)
			{
				writer.Write((bool)obj);
				return;
			}
			if (obj is long)
			{
				writer.Write((long)obj);
				return;
			}
			if (obj is Array)
			{
				writer.WriteArrayStart();
				foreach (object elem in (Array)obj)
				{
					WriteValue(elem, writer, writer_is_private, depth + 1);
				}
				writer.WriteArrayEnd();
				return;
			}
			if (obj is IList)
			{
				writer.WriteArrayStart();
				foreach (object elem2 in (IList)obj)
				{
					WriteValue(elem2, writer, writer_is_private, depth + 1);
				}
				writer.WriteArrayEnd();
				return;
			}
			if (obj is IDictionary)
			{
				writer.WriteObjectStart();
				foreach (DictionaryEntry entry in (IDictionary)obj)
				{
					writer.WritePropertyName((string)entry.Key);
					WriteValue(entry.Value, writer, writer_is_private, depth + 1);
				}
				writer.WriteObjectEnd();
				return;
			}
			Type obj_type = obj.GetType();
			if (custom_exporters_table.ContainsKey(obj_type))
			{
				ExporterFunc exporter = custom_exporters_table[obj_type];
				exporter(obj, writer);
				return;
			}
			if (base_exporters_table.ContainsKey(obj_type))
			{
				ExporterFunc exporter2 = base_exporters_table[obj_type];
				exporter2(obj, writer);
				return;
			}
			AddTypeProperties(obj_type);
			IList<PropertyMetadata> props = type_properties[obj_type];
			writer.WriteObjectStart();
			foreach (PropertyMetadata p_data in props)
			{
				writer.WritePropertyName(p_data.Info.Name);
				if (p_data.IsField)
				{
					WriteValue(((FieldInfo)p_data.Info).GetValue(obj), writer, writer_is_private, depth + 1);
				}
				else
				{
					WriteValue(((PropertyInfo)p_data.Info).GetValue(obj, null), writer, writer_is_private, depth + 1);
				}
			}
			writer.WriteObjectEnd();
		}

		// 0xefb68
		public static string ToJson(object obj)
		{
			lock (static_writer_lock)
			{
				static_writer.Reset();
				WriteValue(obj, static_writer, true, 0);
				return static_writer.ToString();
			}
		}

		// 0xefc4c
		public static void ToJson(object obj, JsonWriter writer)
		{
			WriteValue(obj, writer, false, 0);
		}

		// 0xefc90
		public static JsonData ToObject(JsonReader reader)
		{
			// 0xf0ff0
			return (JsonData)ToWrapper(() => new JsonData(), reader);
		}

		// 0xefda0
		public static JsonData ToObject(TextReader reader)
		{
			JsonReader json_reader = new JsonReader(reader);
			// 0xf1028
			return (JsonData)ToWrapper(() => new JsonData(), json_reader);
		}

		// 0xefedc
		public static JsonData ToObject(string json)
		{
			// 0xf1060
			return (JsonData)ToWrapper(() => new JsonData(), json);
		}

		// 0xeffec
		public static T ToObject<T>(JsonReader reader)
		{
			return (T)ReadValue(typeof(T), reader);
		}

		// 0xf0044
		public static T ToObject<T>(TextReader reader)
		{
			JsonReader json_reader = new JsonReader(reader);
			return (T)ReadValue(typeof(T), json_reader);
		}

		// 0xf00c8
		public static T ToObject<T>(string json)
		{
			JsonReader json_reader = new JsonReader(json);
			return (T)ReadValue(typeof(T), json_reader);
		}

		// 0xf014c
		public static IJsonWrapper ToWrapper(WrapperFactory factory, JsonReader reader)
		{
			return ReadValue(factory, reader);
		}

		// 0xf0188
		public static IJsonWrapper ToWrapper(WrapperFactory factory, string json)
		{
			JsonReader reader = new JsonReader(json);
			return ReadValue(factory, reader);
		}

		// 0xf01e8
		public static void RegisterExporter<T>(ExporterFunc<T> exporter)
		{
			// 0x17c254
			ExporterFunc exporter_wrapper = delegate(object obj, JsonWriter writer)
			{
				exporter((T)obj, writer);
			};
			custom_exporters_table[typeof(T)] = exporter_wrapper;
		}

		// 0xf02d0
		public static void RegisterImporter<TJson, TValue>(ImporterFunc<TJson, TValue> importer)
		{
			// 0x17c2f0
			ImporterFunc importer_wrapper = delegate(object input)
			{
				return importer((TJson)input);
			};
			RegisterImporter(custom_importers_table, typeof(TJson), typeof(TValue), importer_wrapper);
		}

		// 0xf03a8
		public static void UnregisterExporters()
		{
			custom_exporters_table.Clear();
		}

		// 0xf0408
		public static void UnregisterImporters()
		{
			custom_importers_table.Clear();
		}
	}
}
