using System;
using System.Globalization;
using System.Windows.Data;
using Localization;

namespace WpfThemes.Converters
{
	internal class LocalizationConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			string text = ((parameter != null) ? parameter.ToString() : null);
			string item = LanguageStorage.GetItem("Style", text);
			return string.IsNullOrEmpty(item) ? text : item;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}
