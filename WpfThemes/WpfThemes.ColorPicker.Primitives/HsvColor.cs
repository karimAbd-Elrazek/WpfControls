using System;
using System.Drawing;
using System.Windows.Media;

namespace WpfThemes.ColorPicker.Primitives
{
	internal class HsvColor
	{
		public double Hue { get; protected set; }

		public double Saturation { get; protected set; }

		public double Value { get; protected set; }

		public HsvColor(double hue, double saturation, double value)
		{
			if (hue < 0.0)
			{
				throw new ArgumentOutOfRangeException(string.Format("Hue: {0}", hue));
			}
			if (hue > 360.0)
			{
				hue = (int)hue % 360;
				if (hue > 359.0)
				{
					hue = 359.0;
				}
			}
			if (saturation < 0.0 || saturation > 1.0)
			{
				throw new ArgumentOutOfRangeException(string.Format("Saturation: {0}", saturation));
			}
			if (value < 0.0 || value > 1.0)
			{
				throw new ArgumentOutOfRangeException(string.Format("Value: {0}", value));
			}
			Hue = hue;
			Saturation = saturation;
			Value = value;
		}

		public static HsvColor RGBToHSV(System.Windows.Media.Color? color)
		{
			if (!color.HasValue)
			{
				return new HsvColor(0.0, 0.0, 0.0);
			}
			System.Drawing.Color color2 = System.Drawing.Color.FromArgb(color.Value.A, color.Value.R, color.Value.G, color.Value.B);
			int num = Math.Max(color2.R, Math.Max(color2.G, color2.B));
			int num2 = Math.Min(color2.R, Math.Min(color2.G, color2.B));
			double num3 = color2.GetHue();
			if (num3 > 359.0)
			{
				num3 = 359.0;
			}
			double saturation = ((num == 0) ? 0.0 : (1.0 - 1.0 * (double)num2 / (double)num));
			double value = (double)num / 255.0;
			return new HsvColor(num3, saturation, value);
		}

		public static System.Windows.Media.Color RGBFromHSV(HsvColor hsvColor)
		{
			int num = Convert.ToInt32(Math.Floor(hsvColor.Hue / 60.0)) % 6;
			double num2 = hsvColor.Hue / 60.0 - Math.Floor(hsvColor.Hue / 60.0);
			double num3 = hsvColor.Value * 255.0;
			byte b = Convert.ToByte(num3);
			byte b2 = Convert.ToByte(num3 * (1.0 - hsvColor.Saturation));
			byte b3 = Convert.ToByte(num3 * (1.0 - num2 * hsvColor.Saturation));
			byte b4 = Convert.ToByte(num3 * (1.0 - (1.0 - num2) * hsvColor.Saturation));
			switch (num)
			{
			case 0:
				return System.Windows.Media.Color.FromArgb(byte.MaxValue, b, b4, b2);
			case 1:
				return System.Windows.Media.Color.FromArgb(byte.MaxValue, b3, b, b2);
			case 2:
				return System.Windows.Media.Color.FromArgb(byte.MaxValue, b2, b, b4);
			case 3:
				return System.Windows.Media.Color.FromArgb(byte.MaxValue, b2, b3, b);
			case 4:
				return System.Windows.Media.Color.FromArgb(byte.MaxValue, b4, b2, b);
			default:
				return System.Windows.Media.Color.FromArgb(byte.MaxValue, b, b2, b3);
			}
		}
	}
}
