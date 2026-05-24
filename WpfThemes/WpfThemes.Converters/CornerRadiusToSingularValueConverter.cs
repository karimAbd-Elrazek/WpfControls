using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace WpfThemes.Converters
{
	internal class CornerRadiusToSingularValueConverter : IValueConverter
	{
		public bool TopLeft { get; set; } = true;


		public bool TopRight { get; set; } = true;


		public bool BottomRight { get; set; } = true;


		public bool BottomLeft { get; set; } = true;


		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is CornerRadius)
			{
				CornerRadius cornerRadius = (CornerRadius)value;
				if (true)
				{
					double topLeft = (TopLeft ? cornerRadius.TopLeft : 0.0);
					double topRight = (TopRight ? cornerRadius.TopRight : 0.0);
					double bottomRight = (BottomRight ? cornerRadius.BottomRight : 0.0);
					double bottomLeft = (BottomLeft ? cornerRadius.BottomLeft : 0.0);
					return new CornerRadius(topLeft, topRight, bottomRight, bottomLeft);
				}
			}
			return value;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}
