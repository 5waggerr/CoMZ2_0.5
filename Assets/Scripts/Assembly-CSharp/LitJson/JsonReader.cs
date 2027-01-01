using System;
using System.Collections.Generic;
using System.IO;

namespace LitJson
{
	public class JsonReader
	{
		private static IDictionary<int, IDictionary<int, int[]>> parse_table;

		private Stack<int> automaton_stack;

		private int current_input;

		private int current_symbol;

		private bool end_of_json;

		private Lexer lexer;

		private bool parser_in_string;

		private bool parser_return;

		private bool read_started;

		private TextReader reader;

		private bool reader_is_owned;

		private object token_value;

		private JsonToken token;

		public bool AllowComments
		{
			// 0xf1268
			get
			{
				return lexer.AllowComments;
			}
			// 0xf12a8
			set
			{
				lexer.AllowComments = value;
			}
		}

		public bool AllowSingleQuotedStrings
		{
			// 0xf12f0
			get
			{
				return lexer.AllowSingleQuotedStrings;
			}
			// 0xf1330
			set
			{
				lexer.AllowSingleQuotedStrings = value;
			}
		}

		public bool EndOfJson
		{
			// 0xf1378
			get
			{
				return end_of_json;
			}
		}

		public JsonToken Token
		{
			// 0xf13ac
			get
			{
				return token;
			}
		}

		public object Value
		{
			// 0xf13e0
			get
			{
				return token_value;
			}
		}

		// 0xf1098
		public JsonReader(string json_text)
			: this(new StringReader(json_text), true)
		{
		}

		// 0xf10f8
		public JsonReader(TextReader reader)
			: this(reader, false)
		{
		}

		// 0xf1138
		private JsonReader(TextReader reader, bool owned)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			parser_in_string = false;
			parser_return = false;
			read_started = false;
			automaton_stack = new Stack<int>();
			automaton_stack.Push((int)ParserToken.End);
			automaton_stack.Push((int)ParserToken.Text);
			lexer = new Lexer(reader);
			end_of_json = false;
			this.reader = reader;
			reader_is_owned = owned;
		}

		// 0xf1240
		static JsonReader()
		{
			PopulateParseTable();
		}

		// 0xf1414
		private static void PopulateParseTable()
		{
			parse_table = new Dictionary<int, IDictionary<int, int[]>>();
			TableAddRow(ParserToken.Array);
			TableAddCol(ParserToken.Array, '[', '[', (int)ParserToken.ArrayPrime);
			TableAddRow(ParserToken.ArrayPrime);
			TableAddCol(ParserToken.ArrayPrime, '"', (int)ParserToken.Value, (int)ParserToken.ValueRest, ']');
			TableAddCol(ParserToken.ArrayPrime, '[', (int)ParserToken.Value, (int)ParserToken.ValueRest, ']');
			TableAddCol(ParserToken.ArrayPrime, ']', ']');
			TableAddCol(ParserToken.ArrayPrime, '{', (int)ParserToken.Value, (int)ParserToken.ValueRest, ']');
			TableAddCol(ParserToken.ArrayPrime, (int)ParserToken.Number, (int)ParserToken.Value, (int)ParserToken.ValueRest, ']');
			TableAddCol(ParserToken.ArrayPrime, (int)ParserToken.True, (int)ParserToken.Value, (int)ParserToken.ValueRest, ']');
			TableAddCol(ParserToken.ArrayPrime, (int)ParserToken.False, (int)ParserToken.Value, (int)ParserToken.ValueRest, ']');
			TableAddCol(ParserToken.ArrayPrime, (int)ParserToken.Null, (int)ParserToken.Value, (int)ParserToken.ValueRest, ']');
			TableAddRow(ParserToken.Object);
			TableAddCol(ParserToken.Object, '{', '{', (int)ParserToken.ObjectPrime);
			TableAddRow(ParserToken.ObjectPrime);
			TableAddCol(ParserToken.ObjectPrime, '"', (int)ParserToken.Pair, (int)ParserToken.PairRest, '}');
			TableAddCol(ParserToken.ObjectPrime, '}', '}');
			TableAddRow(ParserToken.Pair);
			TableAddCol(ParserToken.Pair, '"', (int)ParserToken.String, ':', (int)ParserToken.Value);
			TableAddRow(ParserToken.PairRest);
			TableAddCol(ParserToken.PairRest, ',', ',', (int)ParserToken.Pair, (int)ParserToken.PairRest);
			TableAddCol(ParserToken.PairRest, '}', (int)ParserToken.Epsilon);
			TableAddRow(ParserToken.String);
			TableAddCol(ParserToken.String, '"', '"', (int)ParserToken.CharSeq, '"');
			TableAddRow(ParserToken.Text);
			TableAddCol(ParserToken.Text, '[', (int)ParserToken.Array);
			TableAddCol(ParserToken.Text, '{', (int)ParserToken.Object);
			TableAddRow(ParserToken.Value);
			TableAddCol(ParserToken.Value, '"', (int)ParserToken.String);
			TableAddCol(ParserToken.Value, '[', (int)ParserToken.Array);
			TableAddCol(ParserToken.Value, '{', (int)ParserToken.Object);
			TableAddCol(ParserToken.Value, (int)ParserToken.Number, (int)ParserToken.Number);
			TableAddCol(ParserToken.Value, (int)ParserToken.True, (int)ParserToken.True);
			TableAddCol(ParserToken.Value, (int)ParserToken.False, (int)ParserToken.False);
			TableAddCol(ParserToken.Value, (int)ParserToken.Null, (int)ParserToken.Null);
			TableAddRow(ParserToken.ValueRest);
			TableAddCol(ParserToken.ValueRest, ',', ',', (int)ParserToken.Value, (int)ParserToken.ValueRest);
			TableAddCol(ParserToken.ValueRest, ']', (int)ParserToken.Epsilon);
		}

		// 0xf1e74
		private static void TableAddCol(ParserToken row, int col, params int[] symbols)
		{
			parse_table[(int)row].Add(col, symbols);
		}

		// 0xf1f14
		private static void TableAddRow(ParserToken rule)
		{
			parse_table.Add((int)rule, new Dictionary<int, int[]>());
		}

		// 0xf1fa8
		private void ProcessNumber(string number)
		{
			if (number.IndexOf('.') != -1 || number.IndexOf('e') != -1 || number.IndexOf('E') != -1)
			{
				double result;
				if (double.TryParse(number, out result))
				{
					token = JsonToken.Double;
					token_value = result;
					return;
				}
			}
			int result2;
			if (int.TryParse(number, out result2))
			{
				token = JsonToken.Int;
				token_value = result2;
				return;
			}
			long result3;
			if (long.TryParse(number, out result3))
			{
				token = JsonToken.Long;
				token_value = result3;
				return;
			}
			token = JsonToken.Int;
			token_value = 0;
		}

		// 0xf2168
		private void ProcessSymbol()
		{
			if (current_symbol == '[')
			{
				token = JsonToken.ArrayStart;
				parser_return = true;
			}
			else if (current_symbol == ']')
			{
				token = JsonToken.ArrayEnd;
				parser_return = true;
			}
			else if (current_symbol == '{')
			{
				token = JsonToken.ObjectStart;
				parser_return = true;
			}
			else if (current_symbol == '}')
			{
				token = JsonToken.ObjectEnd;
				parser_return = true;
			}
			else if (current_symbol == '"')
			{
				if (parser_in_string)
				{
					parser_in_string = false;
					parser_return = true;
					return;
				}
				if (token == JsonToken.None)
				{
					token = JsonToken.String;
				}
				parser_in_string = true;
			}
			else if (current_symbol == (int)ParserToken.CharSeq)
			{
				token_value = lexer.StringValue;
			}
			else if (current_symbol == (int)ParserToken.False)
			{
				token = JsonToken.Boolean;
				token_value = false;
				parser_return = true;
			}
			else if (current_symbol == (int)ParserToken.Null)
			{
				token = JsonToken.Null;
				parser_return = true;
			}
			else if (current_symbol == (int)ParserToken.Number)
			{
				ProcessNumber(lexer.StringValue);
				parser_return = true;
			}
			else if (current_symbol == (int)ParserToken.Pair)
			{
				token = JsonToken.PropertyName;
			}
			else if (current_symbol == (int)ParserToken.True)
			{
				token = JsonToken.Boolean;
				token_value = true;
				parser_return = true;
			}
		}

		// 0xf239c
		private bool ReadToken()
		{
			if (end_of_json)
			{
				return false;
			}
			lexer.NextToken();
			if (lexer.EndOfInput)
			{
				Close();
				return false;
			}
			current_input = lexer.Token;
			return true;
		}

		// 0xf242c
		public void Close()
		{
			if (!end_of_json)
			{
				end_of_json = true;
				if (reader_is_owned)
				{
					reader.Close();
				}
				reader = null;
			}
		}

		// 0xf2494
		public bool Read()
		{
			if (end_of_json)
			{
				return false;
			}
			parser_in_string = false;
			parser_return = false;
			token = JsonToken.None;
			token_value = null;
			if (!read_started)
			{
				read_started = true;
				if (!ReadToken())
				{
					return false;
				}
			}
			while (true)
			{
				if (parser_return)
				{
					return true;
				}
				current_symbol = automaton_stack.Pop();
				ProcessSymbol();
				if (current_symbol == current_input)
				{
					if (!ReadToken())
					{
						break;
					}
					continue;
				}
				if (current_symbol == (int)ParserToken.End)
				{
					Console.WriteLine("Input is {0}", current_input);
					throw new JsonException("Input text has extra data after parsing JSON text");
				}
				int[] entry_symbols;
				try
				{
					entry_symbols = parse_table[current_symbol][current_input];
				}
				catch (KeyNotFoundException e)
				{
					throw new JsonException((ParserToken)current_input, e);
				}
				if (entry_symbols[0] != (int)ParserToken.Epsilon)
				{
					for (int i = entry_symbols.Length - 1; i >= 0; i--)
					{
						automaton_stack.Push(entry_symbols[i]);
					}
				}
			}
			if (automaton_stack.Peek() != (int)ParserToken.End)
			{
				throw new JsonException("Input doesn't evaluate to proper JSON text");
			}
			if (parser_return)
			{
				return true;
			}
			return false;
		}
	}
}
