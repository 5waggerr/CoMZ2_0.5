using System;
using System.Collections.Generic;

namespace LitJson
{
	internal struct ObjectMetadata
	{
		private Type element_type;

		private bool is_dictionary;

		private IDictionary<string, PropertyMetadata> properties;

		public Type ElementType
		{
			// 0xeaf5c
			get
			{
				if (element_type == null)
				{
					return typeof(JsonData);
				}
				return element_type;
			}
			// 0xeafb4
			set
			{
				element_type = value;
			}
		}

		public bool IsDictionary
		{
			// 0xeaff0
			get
			{
				return is_dictionary;
			}
			// 0xeb024
			set
			{
				is_dictionary = value;
			}
		}

		public IDictionary<string, PropertyMetadata> Properties
		{
			// 0xeb060
			get
			{
				return properties;
			}
			// 0xeb094
			set
			{
				properties = value;
			}
		}
	}
}
