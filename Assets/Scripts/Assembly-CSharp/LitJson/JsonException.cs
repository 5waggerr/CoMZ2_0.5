using System;

namespace LitJson
{
	public class JsonException : ApplicationException
	{
		// 0xeab44
		public JsonException()
		{
		}

		// 0xeab78
		internal JsonException(ParserToken token)
			: base(string.Format("Invalid token '{0}' in input string", token))
		{
		}

		// 0xeabf0
		internal JsonException(ParserToken token, Exception inner_exception)
			: base(string.Format("Invalid token '{0}' in input string", token), inner_exception)
		{
		}

		// 0xeac70
		internal JsonException(int c)
			: base(string.Format("Invalid character '{0}' in input string", (char)c))
		{
		}

		// 0xeace8
		internal JsonException(int c, Exception inner_exception)
			: base(string.Format("Invalid character '{0}' in input string", (char)c), inner_exception)
		{
		}

		// 0xead68
		public JsonException(string message)
			: base(message)
		{
		}

		// 0xeada4
		public JsonException(string message, Exception inner_exception)
			: base(message, inner_exception)
		{
		}
	}
}
