using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace WpfThemes.ColorPicker.Converters
{
	public class WindowContentBorderMarginConverter : IMultiValueConverter
	{
		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
		{
			double num = (double)values[0];
			double bottom = (double)values[1];
			switch ((string)parameter)
			{
			case "0":
				return new Thickness(num, 0.0, num, bottom);
			case "1":
				return new Thickness(0.0, 0.0, num, bottom);
			case "2":
				return new Thickness(0.0, 0.0, num, 0.0);
			default:
				throw new NotSupportedException("'parameter' for WindowContentBorderMarginConverter is not valid.");
			}
		}

		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}
