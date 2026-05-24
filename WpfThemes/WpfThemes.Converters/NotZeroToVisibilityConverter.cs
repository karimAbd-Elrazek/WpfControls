using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace WpfThemes.Converters
{
	internal class NotZeroToVisibilityConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			double result;
			double.TryParse((value ?? "").ToString(), out result);
			return (!(Math.Abs(result) > 0.0)) ? Visibility.Collapsed : Visibility.Visible;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			return Binding.DoNothing;
		}
	}
}
