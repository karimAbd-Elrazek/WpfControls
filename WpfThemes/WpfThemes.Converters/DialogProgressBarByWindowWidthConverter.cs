using System;
using System.Globalization;
using System.Windows.Data;

namespace WpfThemes.Converters
{
	internal class DialogProgressBarByWindowWidthConverter : IValueConverter
	{
		public int SidePartOfWindow { get; set; } = 5;


		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is double)
			{
				double num = (double)value;
				if (true)
				{
					double num2 = num / (double)SidePartOfWindow;
					return num - 2.0 * num2;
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
