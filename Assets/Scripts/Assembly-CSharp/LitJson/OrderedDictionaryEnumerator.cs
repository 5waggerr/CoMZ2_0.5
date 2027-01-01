using System.Collections;
using System.Collections.Generic;

namespace LitJson
{
	internal class OrderedDictionaryEnumerator : IEnumerator, IDictionaryEnumerator
	{
		private IEnumerator<KeyValuePair<string, JsonData>> list_enumerator;

		public object Current
		{
			// 0xea85c
			get
			{
				return Entry;
			}
		}

		public DictionaryEntry Entry
		{
			// 0xea8c0
			get
			{
				KeyValuePair<string, JsonData> current = list_enumerator.Current;
				return new DictionaryEntry(current.Key, current.Value);
			}
		}

		public object Key
		{
			// 0xea994
			get
			{
				return list_enumerator.Current.Key;
			}
		}

		public object Value
		{
			// 0xeaa14
			get
			{
				return list_enumerator.Current.Value;
			}
		}

		// 0xea820
		public OrderedDictionaryEnumerator(IEnumerator<KeyValuePair<string, JsonData>> enumerator)
		{
			list_enumerator = enumerator;
		}

		// 0xeaa94
		public bool MoveNext()
		{
			return list_enumerator.MoveNext();
		}

		// 0xeaaec
		public void Reset()
		{
			list_enumerator.Reset();
		}
	}
}
