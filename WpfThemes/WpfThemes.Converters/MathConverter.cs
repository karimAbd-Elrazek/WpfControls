using System;
using System.Globalization;
using System.Windows.Data;

namespace WpfThemes.Converters
{
	internal sealed class MathConverter : IValueConverter
	{
		public MathOperation Operation { get; set; }

		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			try
			{
				double num = System.Convert.ToDouble(value, CultureInfo.InvariantCulture);
				double num2 = System.Convert.ToDouble(parameter, CultureInfo.InvariantCulture);
				switch (Operation)
				{
				case MathOperation.Add:
					return num + num2;
				case MathOperation.Divide:
					return num / num2;
				case MathOperation.Multiply:
					return num * num2;
				case MathOperation.Subtract:
					return num - num2;
				default:
					return Binding.DoNothing;
				}
			}
			catch (FormatException)
			{
				return Binding.DoNothing;
			}
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			return Binding.DoNothing;
		}
	}
}
