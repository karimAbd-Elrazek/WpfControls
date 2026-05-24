using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace WpfThemes.Converters
{
	internal class CornerRadiusToUnderlineMarginConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is CornerRadius)
			{
				CornerRadius cornerRadius = (CornerRadius)value;
				if (true)
				{
					return new Thickness(cornerRadius.BottomLeft, 0.0, cornerRadius.BottomRight, 0.0);
				}
			}
			return value;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			return value;
		}
	}
}
