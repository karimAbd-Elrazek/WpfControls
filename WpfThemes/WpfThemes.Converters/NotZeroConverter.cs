using System;
using System.Globalization;
using System.Windows.Data;

namespace WpfThemes.Converters
{
	internal class NotZeroConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			double result;
			if (double.TryParse((value ?? "").ToString(), out result))
			{
				return Math.Abs(result) > 0.0;
			}
			return null;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			return Binding.DoNothing;
		}
	}
}
