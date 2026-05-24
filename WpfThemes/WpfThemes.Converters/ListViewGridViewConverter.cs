using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;

namespace WpfThemes.Converters
{
	internal class ListViewGridViewConverter : IValueConverter
	{
		public object DefaultValue { get; set; }

		public object ViewValue { get; set; }

		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			ListView listView = value as ListView;
			if (listView != null)
			{
				return (listView.View != null) ? ViewValue : DefaultValue;
			}
			return (value is ViewBase) ? ViewValue : DefaultValue;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			return Binding.DoNothing;
		}
	}
}
