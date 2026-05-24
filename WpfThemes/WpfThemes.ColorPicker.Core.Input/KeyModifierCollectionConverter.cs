using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;
using System.Security;

namespace WpfThemes.ColorPicker.Core.Input
{
	public sealed class KeyModifierCollectionConverter : TypeConverter
	{
		private static readonly TypeConverter _keyModifierConverter = TypeDescriptor.GetConverter(typeof(KeyModifier));

		public override bool CanConvertFrom(ITypeDescriptorContext typeDescriptorContext, Type type)
		{
			return _keyModifierConverter.CanConvertFrom(typeDescriptorContext, type);
		}

		public override bool CanConvertTo(ITypeDescriptorContext typeDescriptorContext, Type type)
		{
			return type == typeof(InstanceDescriptor) || type == typeof(KeyModifierCollection) || type == typeof(string);
		}

		public override object ConvertFrom(ITypeDescriptorContext typeDescriptorContext, CultureInfo cultureInfo, object value)
		{
			KeyModifierCollection keyModifierCollection = new KeyModifierCollection();
			string text = value as string;
			if (value == null || (text != null && text.Trim() == string.Empty))
			{
				keyModifierCollection.Add(KeyModifier.None);
			}
			else
			{
				string[] array = text.Split(new char[4] { '+', ' ', '|', ',' }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string value2 in array)
				{
					keyModifierCollection.Add((KeyModifier)_keyModifierConverter.ConvertFrom(typeDescriptorContext, cultureInfo, value2));
				}
				if (keyModifierCollection.Count == 0)
				{
					keyModifierCollection.Add(KeyModifier.None);
				}
			}
			return keyModifierCollection;
		}

		public override object ConvertTo(ITypeDescriptorContext typeDescriptorContext, CultureInfo cultureInfo, object value, Type destinationType)
		{
			if (value == null || ((KeyModifierCollection)value).Count == 0)
			{
				if (destinationType == typeof(InstanceDescriptor))
				{
					object result = null;
					try
					{
						result = ConstructInstanceDescriptor();
					}
					catch (SecurityException)
					{
					}
					return result;
				}
				if (destinationType == typeof(string))
				{
					return _keyModifierConverter.ConvertTo(typeDescriptorContext, cultureInfo, KeyModifier.None, destinationType);
				}
			}
			if (destinationType == typeof(string))
			{
				string text = string.Empty;
				foreach (KeyModifier item in (KeyModifierCollection)value)
				{
					if (text != string.Empty)
					{
						text += "+";
					}
					string text2 = text;
					object obj = _keyModifierConverter.ConvertTo(typeDescriptorContext, cultureInfo, item, destinationType);
					text = text2 + ((obj != null) ? obj.ToString() : null);
				}
				return text;
			}
			return null;
		}

		private static object ConstructInstanceDescriptor()
		{
			ConstructorInfo constructor = typeof(KeyModifierCollection).GetConstructor(new Type[0]);
			return new InstanceDescriptor(constructor, new object[0]);
		}
	}
}
