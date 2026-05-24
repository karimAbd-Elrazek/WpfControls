using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace WpfThemes.Converters
{
	[MarkupExtensionReturnType(typeof(ToLowerConverter))]
	internal class ToLowerConverter : MarkupConverter
	{
		private static ToLowerConverter _instance;

		static ToLowerConverter()
		{
		}

		public override object ProvideValue(IServiceProvider serviceProvider)
		{
			return _instance ?? (_instance = new ToLowerConverter());
		}

		protected override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			string text = value as string;
			return (text != null) ? text.ToLower() : value;
		}

		protected override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			return Binding.DoNothing;
		}
	}
}
