using System;
using System.Globalization;
using System.Windows.Data;

namespace WpfThemes.Converters
{
	internal sealed class MathMultipleConverter : IMultiValueConverter
	{
		public MathOperation Operation { get; set; }

		public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value == null || value.Length < 2 || value[0] == null || value[1] == null)
			{
				return Binding.DoNothing;
			}
			double result;
			double result2;
			if (!double.TryParse(value[0].ToString(), out result) || !double.TryParse(value[1].ToString(), out result2))
			{
				return 0;
			}
			switch (Operation)
			{
			default:
				return result + result2;
			case MathOperation.Divide:
				return result / result2;
			case MathOperation.Multiply:
				return result * result2;
			case MathOperation.Subtract:
				return result - result2;
			}
		}

		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}
