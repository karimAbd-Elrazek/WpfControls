using System;
using System.Globalization;
using System.Windows.Data;

namespace WpfThemes.ColorPicker.Converters
{
	[ValueConversion(typeof(double), typeof(double))]
	public sealed class FactorToDoubleConverter : IValueConverter
	{
		public double Factor { get; set; }

		public FactorToDoubleConverter()
		{
			Factor = 100.0;
		}

		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is float)
			{
				float num = (float)value;
				return num * (float)Factor;
			}
			if (value is double)
			{
				double num2 = (double)value;
				return num2 * Factor;
			}
			return Binding.DoNothing;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is float)
			{
				float num = (float)value;
				return num / (float)Factor;
			}
			if (value is double)
			{
				double num2 = (double)value;
				return num2 / Factor;
			}
			return Binding.DoNothing;
		}
	}
}
