using System;
using System.Globalization;
using System.Windows.Data;
using Localization;

namespace WpfThemes.Converters
{
	internal class TextBoxContextMenuLocalizationConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			string text = ((parameter != null) ? parameter.ToString().ToLower() : null);
			string item = LanguageStorage.GetItem("Common", text);
			return string.IsNullOrEmpty(item) ? ("_" + text) : ("_" + item);
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}
