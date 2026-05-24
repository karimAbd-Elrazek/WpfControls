using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace WpfThemes.Converters.CircularProgressBar
{
	internal class ArcEndPointConverter : IMultiValueConverter
	{
		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
		{
			double num = values[0].ExtractDouble();
			double num2 = values[1].ExtractDouble();
			double num3 = values[2].ExtractDouble();
			double num4 = values[3].ExtractDouble();
			if (new double[4] { num, num2, num3, num4 }.AnyNan())
			{
				return Binding.DoNothing;
			}
			if (values.Length == 5)
			{
				double num5 = values[4].ExtractDouble();
				if (!double.IsNaN(num5) && num5 > 0.0)
				{
					num2 = (num4 - num3) * num5;
				}
			}
			double num6 = ((num4 <= num3) ? 1.0 : ((num2 - num3) / (num4 - num3)));
			double num7 = 360.0 * num6;
			double num8 = num7 * (Math.PI / 180.0);
			Point point = new Point(num / 2.0, num / 2.0);
			double num9 = num / 2.0;
			double num10 = Math.Cos(num8) * num9;
			double num11 = Math.Sin(num8) * num9;
			return new Point(point.X + num11, point.Y - num10);
		}

		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}
