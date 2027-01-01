using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;

namespace LitJson
{
	public class JsonData : ICollection, IEnumerable, IList, IDictionary, IOrderedDictionary, IJsonWrapper
	{
		private IList<JsonData> inst_array;

		private bool inst_boolean;

		private double inst_double;

		private int inst_int;

		private long inst_long;

		private IDictionary<string, JsonData> inst_object;

		private string inst_string;

		private string json;

		private JsonDataType type;

		private IList<KeyValuePair<string, JsonData>> object_list;

		int ICollection.Count
		{
			// 0xe6df8
			get
			{
				return Count;
			}
		}

		bool ICollection.IsSynchronized
		{
			// 0xe6e30
			get
			{
				return EnsureCollection().IsSynchronized;
			}
		}

		object ICollection.SyncRoot
		{
			// 0xe6e88
			get
			{
				return EnsureCollection().SyncRoot;
			}
		}

		bool IDictionary.IsFixedSize
		{
			// 0xe6ee0
			get
			{
				return EnsureDictionary().IsFixedSize;
			}
		}

		bool IDictionary.IsReadOnly
		{
			// 0xe6f38
			get
			{
				return EnsureDictionary().IsReadOnly;
			}
		}

		ICollection IDictionary.Keys
		{
			// 0xe6f90
			get
			{
				EnsureDictionary();
				IList<string> keys = new List<string>();
				foreach (KeyValuePair<string, JsonData> entry in object_list)
				{
					keys.Add(entry.Key);
				}
				return (ICollection)keys;
			}
		}

		ICollection IDictionary.Values
		{
			// 0xe71fc
			get
			{
				EnsureDictionary();
				IList<JsonData> values = new List<JsonData>();
				foreach (KeyValuePair<string, JsonData> entry in object_list)
				{
					values.Add(entry.Value);
				}
				return (ICollection)values;
			}
		}

		bool IJsonWrapper.IsArray
		{
			// 0xe7468
			get
			{
				return type == JsonDataType.Array;
			}
		}

		bool IJsonWrapper.IsBoolean
		{
			// 0xe74a8
			get
			{
				return type == JsonDataType.Boolean;
			}
		}

		bool IJsonWrapper.IsDouble
		{
			// 0xe74e8
			get
			{
				return type == JsonDataType.Double;
			}
		}

		bool IJsonWrapper.IsInt
		{
			// 0xe7528
			get
			{
				return type == JsonDataType.Int;
			}
		}

		bool IJsonWrapper.IsLong
		{
			// 0xe7568
			get
			{
				return type == JsonDataType.Long;
			}
		}

		bool IJsonWrapper.IsObject
		{
			// 0xe75a8
			get
			{
				return type == JsonDataType.Object;
			}
		}

		bool IJsonWrapper.IsString
		{
			// 0xe75e8
			get
			{
				return type == JsonDataType.String;
			}
		}

		bool IList.IsFixedSize
		{
			// 0xe7628
			get
			{
				return EnsureList().IsFixedSize;
			}
		}

		bool IList.IsReadOnly
		{
			// 0xe7680
			get
			{
				return EnsureList().IsReadOnly;
			}
		}

		object IDictionary.this[object key]
		{
			// 0xe76d8
			get
			{
				return EnsureDictionary()[key];
			}
			// 0xe7738
			set
			{
				if (!(key is string))
				{
					throw new ArgumentException("The key has to be a string");
				}
				JsonData data = ToJsonData(value);
				this[(string)key] = data;
			}
		}

		object IOrderedDictionary.this[int idx]
		{
			// 0xe7848
			get
			{
				EnsureDictionary();
				return object_list[idx].Value;
			}
			// 0xe78d8
			set
			{
				EnsureDictionary();
				JsonData data = ToJsonData(value);
				KeyValuePair<string, JsonData> old_entry = object_list[idx];
				inst_object[old_entry.Key] = data;
				KeyValuePair<string, JsonData> entry = new KeyValuePair<string, JsonData>(old_entry.Key, data);
				object_list[idx] = entry;
			}
		}

		object IList.this[int index]
		{
			// 0xe7a4c
			get
			{
				return EnsureList()[index];
			}
			// 0xe7aac
			set
			{
				EnsureList();
				JsonData data = ToJsonData(value);
				this[index] = data;
			}
		}

		public int Count
		{
			// 0xe896c
			get
			{
				return EnsureCollection().Count;
			}
		}

		public bool IsArray
		{
			// 0xe89c4
			get
			{
				return type == JsonDataType.Array;
			}
		}

		public bool IsBoolean
		{
			// 0xe8a04
			get
			{
				return type == JsonDataType.Boolean;
			}
		}

		public bool IsDouble
		{
			// 0xe8a44
			get
			{
				return type == JsonDataType.Double;
			}
		}

		public bool IsInt
		{
			// 0xe8a84
			get
			{
				return type == JsonDataType.Int;
			}
		}

		public bool IsLong
		{
			// 0xe8ac4
			get
			{
				return type == JsonDataType.Long;
			}
		}

		public bool IsObject
		{
			// 0xe8b04
			get
			{
				return type == JsonDataType.Object;
			}
		}

		public bool IsString
		{
			// 0xe8b44
			get
			{
				return type == JsonDataType.String;
			}
		}

		public JsonData this[string prop_name]
		{
			// 0xe8b84
			get
			{
				EnsureDictionary();
				return inst_object[prop_name];
			}
			// 0xe8bec
			set
			{
				EnsureDictionary();
				KeyValuePair<string, JsonData> entry = new KeyValuePair<string, JsonData>(prop_name, value);
				if (inst_object.ContainsKey(prop_name))
				{
					for (int i = 0; i < object_list.Count; i++)
					{
						if (object_list[i].Key == prop_name)
						{
							object_list[i] = entry;
							break;
						}
					}
				}
				else
				{
					object_list.Add(entry);
				}
				inst_object[prop_name] = value;
				json = null;
			}
		}

		public JsonData this[int index]
		{
			// 0xe8e0c
			get
			{
				EnsureCollection();
				if (type == JsonDataType.Array)
				{
					return inst_array[index];
				}
				return object_list[index].Value;
			}
			// 0xe8ed4
			set
			{
				EnsureCollection();
				if (type == JsonDataType.Array)
				{
					inst_array[index] = value;
				}
				else
				{
					KeyValuePair<string, JsonData> entry = object_list[index];
					KeyValuePair<string, JsonData> new_entry = new KeyValuePair<string, JsonData>(entry.Key, value);
					object_list[index] = new_entry;
					inst_object[entry.Key] = value;
				}
				json = null;
			}
		}

		// 0xe6948
		public JsonData()
		{
		}

		// 0xe6974
		public JsonData(bool boolean)
		{
			type = JsonDataType.Boolean;
			inst_boolean = boolean;
		}

		// 0xe69b8
		public JsonData(double number)
		{
			type = JsonDataType.Double;
			inst_double = number;
		}

		// 0xe6a00
		public JsonData(int number)
		{
			type = JsonDataType.Int;
			inst_int = number;
		}

		// 0xe6a44
		public JsonData(long number)
		{
			type = JsonDataType.Long;
			inst_long = number;
		}

		// 0xe6a90
		public JsonData(object obj)
		{
			if (obj is bool)
			{
				type = JsonDataType.Boolean;
				inst_boolean = (bool)obj;
				return;
			}
			if (obj is double)
			{
				type = JsonDataType.Double;
				inst_double = (double)obj;
				return;
			}
			if (obj is int)
			{
				type = JsonDataType.Int;
				inst_int = (int)obj;
				return;
			}
			if (obj is long)
			{
				type = JsonDataType.Long;
				inst_long = (long)obj;
				return;
			}
			if (obj is string)
			{
				type = JsonDataType.String;
				inst_string = (string)obj;
				return;
			}
			throw new ArgumentException("Unable to wrap the given object with JsonData");
		}

		// 0xe6db4
		public JsonData(string str)
		{
			type = JsonDataType.String;
			inst_string = str;
		}

		// 0xe7b04
		void ICollection.CopyTo(Array array, int index)
		{
			EnsureCollection().CopyTo(array, index);
		}

		// 0xe7b6c
		void IDictionary.Add(object key, object value)
		{
			JsonData data = ToJsonData(value);
			EnsureDictionary().Add(key, data);
			KeyValuePair<string, JsonData> entry = new KeyValuePair<string, JsonData>((string)key, data);
			object_list.Add(entry);
			json = null;
		}

		// 0xe7cc4
		void IDictionary.Clear()
		{
			EnsureDictionary().Clear();
			object_list.Clear();
			json = null;
		}

		// 0xe7d4c
		bool IDictionary.Contains(object key)
		{
			return EnsureDictionary().Contains(key);
		}

		// 0xe7dac
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return ((IOrderedDictionary)this).GetEnumerator();
		}

		// 0xe7e00
		void IDictionary.Remove(object key)
		{
			EnsureDictionary().Remove(key);
			for (int i = 0; i < object_list.Count; i++)
			{
				if (object_list[i].Key == (string)key)
				{
					object_list.RemoveAt(i);
					break;
				}
			}
			json = null;
		}

		// 0xe7f84
		IEnumerator IEnumerable.GetEnumerator()
		{
			return EnsureCollection().GetEnumerator();
		}

		// 0xe7fdc
		bool IJsonWrapper.GetBoolean()
		{
			if (type != JsonDataType.Boolean)
			{
				throw new InvalidOperationException("JsonData instance doesn't hold a boolean");
			}
			return inst_boolean;
		}

		// 0xe8054
		double IJsonWrapper.GetDouble()
		{
			if (type != JsonDataType.Double)
			{
				throw new InvalidOperationException("JsonData instance doesn't hold a double");
			}
			return inst_double;
		}

		// 0xe80d0
		int IJsonWrapper.GetInt()
		{
			if (type != JsonDataType.Int)
			{
				throw new InvalidOperationException("JsonData instance doesn't hold an int");
			}
			return inst_int;
		}

		// 0xe8148
		long IJsonWrapper.GetLong()
		{
			if (type != JsonDataType.Long)
			{
				throw new InvalidOperationException("JsonData instance doesn't hold a long");
			}
			return inst_long;
		}

		// 0xe81bc
		string IJsonWrapper.GetString()
		{
			if (type != JsonDataType.String)
			{
				throw new InvalidOperationException("JsonData instance doesn't hold a string");
			}
			return inst_string;
		}

		// 0xe8234
		void IJsonWrapper.SetBoolean(bool val)
		{
			type = JsonDataType.Boolean;
			inst_boolean = val;
			json = null;
		}

		// 0xe827c
		void IJsonWrapper.SetDouble(double val)
		{
			type = JsonDataType.Double;
			inst_double = val;
			json = null;
		}

		// 0xe82c8
		void IJsonWrapper.SetInt(int val)
		{
			type = JsonDataType.Int;
			inst_int = val;
			json = null;
		}

		// 0xe8310
		void IJsonWrapper.SetLong(long val)
		{
			type = JsonDataType.Long;
			inst_long = val;
			json = null;
		}

		// 0xe8364
		void IJsonWrapper.SetString(string val)
		{
			type = JsonDataType.String;
			inst_string = val;
			json = null;
		}

		// 0xe83ac
		string IJsonWrapper.ToJson()
		{
			return ToJson();
		}

		// 0xe83e4
		void IJsonWrapper.ToJson(JsonWriter writer)
		{
			ToJson(writer);
		}

		// 0xe8424
		int IList.Add(object value)
		{
			return Add(value);
		}

		// 0xe8464
		void IList.Clear()
		{
			EnsureList().Clear();
			json = null;
		}

		// 0xe84c8
		bool IList.Contains(object value)
		{
			return EnsureList().Contains(value);
		}

		// 0xe8528
		int IList.IndexOf(object value)
		{
			return EnsureList().IndexOf(value);
		}

		// 0xe8588
		void IList.Insert(int index, object value)
		{
			EnsureList().Insert(index, value);
			json = null;
		}

		// 0xe85fc
		void IList.Remove(object value)
		{
			EnsureList().Remove(value);
			json = null;
		}

		// 0xe8668
		void IList.RemoveAt(int index)
		{
			EnsureList().RemoveAt(index);
			json = null;
		}

		// 0xe86d4
		IDictionaryEnumerator IOrderedDictionary.GetEnumerator()
		{
			EnsureDictionary();
			return new OrderedDictionaryEnumerator(object_list.GetEnumerator());
		}

		// 0xe8754
		void IOrderedDictionary.Insert(int idx, object key, object value)
		{
			string property = (string)key;
			JsonData data = ToJsonData(value);
			this[property] = data;
			KeyValuePair<string, JsonData> entry = new KeyValuePair<string, JsonData>(property, data);
			object_list.Insert(idx, entry);
		}

		// 0xe8884
		void IOrderedDictionary.RemoveAt(int idx)
		{
			EnsureDictionary();
			inst_object.Remove(object_list[idx].Key);
			object_list.RemoveAt(idx);
		}

		// 0xe9078
		private ICollection EnsureCollection()
		{
			if (type == JsonDataType.Array)
			{
				return (ICollection)inst_array;
			}
			if (type == JsonDataType.Object)
			{
				return (ICollection)inst_object;
			}
			throw new InvalidOperationException("The JsonData instance has to be initialized first");
		}

		// 0xe92c0
		private IDictionary EnsureDictionary()
		{
			if (type == JsonDataType.Object)
			{
				return (IDictionary)inst_object;
			}
			if (type != JsonDataType.None)
			{
				throw new InvalidOperationException("Instance of JsonData is not a dictionary");
			}
			type = JsonDataType.Object;
			inst_object = new Dictionary<string, JsonData>();
			object_list = new List<KeyValuePair<string, JsonData>>();
			return (IDictionary)inst_object;
		}

		// 0xe9560
		private IList EnsureList()
		{
			if (type == JsonDataType.Array)
			{
				return (IList)inst_array;
			}
			if (type != JsonDataType.None)
			{
				throw new InvalidOperationException("Instance of JsonData is not a list");
			}
			type = JsonDataType.Array;
			inst_array = new List<JsonData>();
			return (IList)inst_array;
		}

		// 0xe97dc
		private JsonData ToJsonData(object obj)
		{
			if (obj is JsonData)
			{
				return (JsonData)obj;
			}
			return new JsonData(obj);
		}

		// 0xe98c4
		private static void WriteJson(IJsonWrapper obj, JsonWriter writer)
		{
			if (obj.IsString)
			{
				writer.Write(obj.GetString());
				return;
			}
			if (obj.IsBoolean)
			{
				writer.Write(obj.GetBoolean());
				return;
			}
			if (obj.IsDouble)
			{
				writer.Write(obj.GetDouble());
				return;
			}
			if (obj.IsInt)
			{
				writer.Write(obj.GetInt());
				return;
			}
			if (obj.IsLong)
			{
				writer.Write(obj.GetLong());
				return;
			}
			if (obj.IsArray)
			{
				writer.WriteArrayStart();
				foreach (JsonData item in (IEnumerable)obj)
				{
					WriteJson(item, writer);
				}
				writer.WriteArrayEnd();
				return;
			}
			if (obj.IsObject)
			{
				writer.WriteObjectStart();
				foreach (DictionaryEntry entry in (IDictionary)obj)
				{
					writer.WritePropertyName((string)entry.Key);
					WriteJson((JsonData)entry.Value, writer);
				}
				writer.WriteObjectEnd();
			}
		}

		// 0xea0d0
		public int Add(object value)
		{
			if (value == null)
			{
				json = null;
				EnsureList();
				return 0;
			}
			JsonData data = ToJsonData(value);
			json = null;
			return EnsureList().Add(data);
		}

		// 0xea16c
		public void Clear()
		{
			if (IsObject)
			{
				((IDictionary)this).Clear();
			}
			else if (IsArray)
			{
				((IList)this).Clear();
			}
		}

		// 0xea21c
		public string ToJson()
		{
			if (json != null)
			{
				return json;
			}
			StringWriter sw = new StringWriter();
			JsonWriter writer = new JsonWriter(sw);
			writer.Validate = false;
			WriteJson(this, writer);
			json = sw.ToString();
			return json;
		}

		// 0xea2e4
		public void ToJson(JsonWriter writer)
		{
			bool old_validate = writer.Validate;
			writer.Validate = false;
			WriteJson(this, writer);
			writer.Validate = old_validate;
		}

		// 0xea350
		public override string ToString()
		{
			switch (type)
			{
			case JsonDataType.Object:
				return "JsonData object";
			case JsonDataType.Array:
				return "JsonData array";
			case JsonDataType.String:
				return inst_string;
			case JsonDataType.Int:
				return inst_int.ToString();
			case JsonDataType.Long:
				return inst_long.ToString();
			case JsonDataType.Double:
				return inst_double.ToString();
			case JsonDataType.Boolean:
				return inst_boolean.ToString();
			default:
				return "Uninitialized JsonData";
			}
		}

		// 0xea418
		public static implicit operator JsonData(bool data)
		{
			return new JsonData(data);
		}

		// 0xea468
		public static implicit operator JsonData(double data)
		{
			return new JsonData(data);
		}

		// 0xea4d0
		public static implicit operator JsonData(int data)
		{
			return new JsonData(data);
		}

		// 0xea520
		public static implicit operator JsonData(long data)
		{
			return new JsonData(data);
		}

		// 0xea578
		public static implicit operator JsonData(string data)
		{
			return new JsonData(data);
		}

		// 0xea5c8
		public static explicit operator bool(JsonData data)
		{
			if (data.type != JsonDataType.Boolean)
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold a double");
			}
			return data.inst_boolean;
		}

		// 0xea640
		public static explicit operator double(JsonData data)
		{
			if (data.type != JsonDataType.Double)
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold a double");
			}
			return data.inst_double;
		}

		// 0xea6bc
		public static explicit operator int(JsonData data)
		{
			if (data.type != JsonDataType.Int)
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold an int");
			}
			return data.inst_int;
		}

		// 0xea734
		public static explicit operator long(JsonData data)
		{
			if (data.type != JsonDataType.Long)
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold an int");
			}
			return data.inst_long;
		}

		// 0xea7a8
		public static explicit operator string(JsonData data)
		{
			if (data.type != JsonDataType.String)
			{
				throw new InvalidCastException("Instance of JsonData doesn't hold a string");
			}
			return data.inst_string;
		}
	}
}
