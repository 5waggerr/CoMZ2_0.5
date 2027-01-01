using System;

namespace LitJson
{
	internal struct ArrayMetadata
	{
		private Type element_type;

		private bool is_array;

		private bool is_list;

		public Type ElementType
		{
			// 0xeade8
			get
			{
				if (element_type == null)
				{
					return typeof(JsonData);
				}
				return element_type;
			}
			// 0xeae40
			set
			{
				element_type = value;
			}
		}

		public bool IsArray
		{
			// 0xeae7c
			get
			{
				return is_array;
			}
			// 0xeaeb0
			set
			{
				is_array = value;
			}
		}

		public bool IsList
		{
			// 0xeaeec
			get
			{
				return is_list;
			}
			// 0xeaf20
			set
			{
				is_list = value;
			}
		}
	}
}
