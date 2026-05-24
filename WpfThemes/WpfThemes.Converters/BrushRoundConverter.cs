using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace WpfThemes.Converters
{
	internal class BrushRoundConverter : IValueConverter
	{
		public Brush HighValue { get; set; } = Brushes.White;


		public Brush LowValue { get; set; } = Brushes.Black;


		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			SolidColorBrush solidColorBrush = value as SolidColorBrush;
			if (solidColorBrush == null)
			{
				return null;
			}
			Color color = solidColorBrush.Color;
			double num = 0.3 * (double)(int)color.R + 0.59 * (double)(int)color.G + 0.11 * (double)(int)color.B;
			return (num < 123.0) ? LowValue : HighValue;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			return Binding.DoNothing;
		}
	}
}
