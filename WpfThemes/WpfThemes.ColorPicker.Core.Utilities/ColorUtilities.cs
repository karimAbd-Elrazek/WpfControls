using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Media;
using WpfThemes.ColorPicker.Primitives;

namespace WpfThemes.ColorPicker.Core.Utilities
{
	internal static class ColorUtilities
	{
		public static readonly Dictionary<string, Color> KnownColors = GetKnownColors();

		public static string GetColorName(this Color color)
		{
			string text = (from kvp in KnownColors
				where kvp.Value.Equals(color)
				select kvp.Key).FirstOrDefault();
			if (string.IsNullOrEmpty(text))
			{
				text = color.ToString();
			}
			return text;
		}

		public static string FormatColorString(string stringToFormat, bool isUsingAlphaChannel)
		{
			if (!isUsingAlphaChannel && stringToFormat.Length == 9)
			{
				return stringToFormat.Remove(1, 2);
			}
			return stringToFormat;
		}

		public static string GetFormatedColorString(Color? colorToFormat, bool isUsingAlphaChannel)
		{
			if (!colorToFormat.HasValue || !colorToFormat.HasValue)
			{
				return string.Empty;
			}
			byte r = colorToFormat.Value.R;
			byte g = colorToFormat.Value.G;
			byte b = colorToFormat.Value.B;
			if (isUsingAlphaChannel)
			{
				byte a = colorToFormat.Value.A;
				return string.Format("{0:X2}{1:X2}{2:X2}{3:X2}", a, r, g, b);
			}
			return string.Format("{0:X2}{1:X2}{2:X2}", r, g, b);
		}

		private static Dictionary<string, Color> GetKnownColors()
		{
			PropertyInfo[] properties = typeof(Colors).GetProperties(BindingFlags.Static | BindingFlags.Public);
			return properties.ToDictionary((PropertyInfo p) => p.Name, (PropertyInfo p) => (Color)p.GetValue(null, null));
		}

		public static List<Color> GenerateHsvSpectrum()
		{
			List<Color> list = new List<Color>(8);
			for (int i = 0; i < 29; i++)
			{
				list.Add(HsvColor.RGBFromHSV(new HsvColor(i * 12, 1.0, 1.0)));
			}
			list.Add(HsvColor.RGBFromHSV(new HsvColor(0.0, 1.0, 1.0)));
			return list;
		}
	}
}
