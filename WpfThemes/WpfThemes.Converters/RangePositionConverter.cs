using System;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace WpfThemes.Converters
{
	internal class RangePositionConverter : IMultiValueConverter
	{
		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
		{
			if (values == null || values.Length != 3 || values.Any((object v) => v == null))
			{
				return Binding.DoNothing;
			}
			double result;
			double result2;
			double result3;
			if (!double.TryParse(values[0].ToString(), out result) || !double.TryParse(values[1].ToString(), out result2) || !double.TryParse(values[2].ToString(), out result3))
			{
				return Binding.DoNothing;
			}
			double num = result3 + (result2 - result3) * result;
			return num;
		}

		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}
