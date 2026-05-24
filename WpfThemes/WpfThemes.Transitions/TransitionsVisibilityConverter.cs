using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace WpfThemes.Transitions
{
	public class TransitionsVisibilityConverter : IValueConverter
	{
		public IOpacityParams FadeInTransition { get; set; }

		public IOpacityParams FadeOutTransition { get; set; }

		public TransitionsVisibilityConverter()
		{
			FadeInTransition = new OpacityParams
			{
				Duration = 500.0,
				From = 0.0,
				To = 1.0
			};
			FadeOutTransition = new OpacityParams
			{
				Duration = 0.0,
				From = 1.0,
				To = 0.0
			};
		}

		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			return ((Visibility)value == Visibility.Visible) ? FadeInTransition : FadeOutTransition;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}
