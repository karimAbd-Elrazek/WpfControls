using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;
using WpfThemes.Controls;

namespace WpfThemes.Converters
{
	internal class HintProxyFabricConverter : IValueConverter
	{
		private static readonly Lazy<HintProxyFabricConverter> _instance = new Lazy<HintProxyFabricConverter>();

		public static HintProxyFabricConverter Instance
		{
			get
			{
				return _instance.Value;
			}
		}

		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			return HintProxyFabric.Get(value as Control);
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			return Binding.DoNothing;
		}
	}
}
