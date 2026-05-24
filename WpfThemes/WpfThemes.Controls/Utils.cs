using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;

namespace WpfThemes.Controls
{
	public static class Utils
	{
		[StructLayout(LayoutKind.Explicit)]
		private struct NanUnion
		{
			[FieldOffset(0)]
			internal double DoubleValue;

			[FieldOffset(0)]
			internal ulong UintValue;
		}

		internal const double DBL_EPSILON = 2.220446049250313E-16;

		internal const float FLT_MIN = 1.1754944E-38f;

		public static bool IsCloseTo(this double value1, double value2)
		{
			if (value1 == value2)
			{
				return true;
			}
			double num = (Math.Abs(value1) + Math.Abs(value2) + 10.0) * 2.220446049250313E-16;
			double num2 = value1 - value2;
			return 0.0 - num < num2 && num > num2;
		}

		public static bool IsLessThan(double value1, double value2)
		{
			return value1 < value2 && !value1.IsCloseTo(value2);
		}

		public static bool IsGreaterThan(this double value1, double value2)
		{
			return value1 > value2 && !value1.IsCloseTo(value2);
		}

		public static bool IsOne(this double value)
		{
			return Math.Abs(value - 1.0) < 2.220446049250313E-15;
		}

		public static bool IsZero(this double value)
		{
			return Math.Abs(value) < 2.220446049250313E-15;
		}

		public static bool IsCloseTo(this Point point1, Point point2)
		{
			return point1.X.IsCloseTo(point2.X) && point1.Y.IsCloseTo(point2.Y);
		}

		public static bool IsCloseTo(this Size size1, Size size2)
		{
			return size1.Width.IsCloseTo(size2.Width) && size1.Height.IsCloseTo(size2.Height);
		}

		public static bool IsCloseTo(this Vector vector1, Vector vector2)
		{
			return vector1.X.IsCloseTo(vector2.X) && vector1.Y.IsCloseTo(vector2.Y);
		}

		public static bool IsCloseTo(this Rect rect1, Rect rect2)
		{
			if (rect1.IsEmpty)
			{
				return rect2.IsEmpty;
			}
			return !rect2.IsEmpty && rect1.X.IsCloseTo(rect2.X) && rect1.Y.IsCloseTo(rect2.Y) && rect1.Height.IsCloseTo(rect2.Height) && rect1.Width.IsCloseTo(rect2.Width);
		}

		public static bool IsNaN(double value)
		{
			NanUnion nanUnion = default(NanUnion);
			nanUnion.DoubleValue = value;
			NanUnion nanUnion2 = nanUnion;
			ulong num = nanUnion2.UintValue & 0xFFF0000000000000uL;
			ulong num2 = nanUnion2.UintValue & 0xFFFFFFFFFFFFFuL;
			return (num == 9218868437227405312L || num == 18442240474082181120uL) && num2 != 0;
		}

		public static double RoundLayoutValue(double value, double dpiScale)
		{
			double num;
			if (!dpiScale.IsCloseTo(1.0))
			{
				num = Math.Round(value * dpiScale) / dpiScale;
				if (IsNaN(num) || double.IsInfinity(num) || num.IsCloseTo(double.MaxValue))
				{
					num = value;
				}
			}
			else
			{
				num = Math.Round(value);
			}
			return num;
		}

		public static bool IsValid(this Thickness thick, bool allowNegative, bool allowNaN, bool allowPositiveInfinity, bool allowNegativeInfinity)
		{
			if (!allowNegative && (thick.Left < 0.0 || thick.Right < 0.0 || thick.Top < 0.0 || thick.Bottom < 0.0))
			{
				return false;
			}
			if (!allowNaN && (IsNaN(thick.Left) || IsNaN(thick.Right) || IsNaN(thick.Top) || IsNaN(thick.Bottom)))
			{
				return false;
			}
			if (!allowPositiveInfinity && (double.IsPositiveInfinity(thick.Left) || double.IsPositiveInfinity(thick.Right) || double.IsPositiveInfinity(thick.Top) || double.IsPositiveInfinity(thick.Bottom)))
			{
				return false;
			}
			if (!allowNegativeInfinity && (double.IsNegativeInfinity(thick.Left) || double.IsNegativeInfinity(thick.Right) || double.IsNegativeInfinity(thick.Top) || double.IsNegativeInfinity(thick.Bottom)))
			{
				return false;
			}
			return true;
		}

		public static Size CollapseThickness(this Thickness thick)
		{
			return new Size(thick.Left + thick.Right, thick.Top + thick.Bottom);
		}

		public static bool IsZero(this Thickness thick)
		{
			return thick.Left.IsZero() && thick.Top.IsZero() && thick.Right.IsZero() && thick.Bottom.IsZero();
		}

		public static bool IsUniform(this Thickness thick)
		{
			return thick.Left.IsCloseTo(thick.Top) && thick.Left.IsCloseTo(thick.Right) && thick.Left.IsCloseTo(thick.Bottom);
		}

		public static bool IsValid(this CornerRadius corner, bool allowNegative, bool allowNaN, bool allowPositiveInfinity, bool allowNegativeInfinity)
		{
			if (!allowNegative && (corner.TopLeft < 0.0 || corner.TopRight < 0.0 || corner.BottomLeft < 0.0 || corner.BottomRight < 0.0))
			{
				return false;
			}
			if (!allowNaN && (IsNaN(corner.TopLeft) || IsNaN(corner.TopRight) || IsNaN(corner.BottomLeft) || IsNaN(corner.BottomRight)))
			{
				return false;
			}
			if (!allowPositiveInfinity && (double.IsPositiveInfinity(corner.TopLeft) || double.IsPositiveInfinity(corner.TopRight) || double.IsPositiveInfinity(corner.BottomLeft) || double.IsPositiveInfinity(corner.BottomRight)))
			{
				return false;
			}
			if (!allowNegativeInfinity && (double.IsNegativeInfinity(corner.TopLeft) || double.IsNegativeInfinity(corner.TopRight) || double.IsNegativeInfinity(corner.BottomLeft) || double.IsNegativeInfinity(corner.BottomRight)))
			{
				return false;
			}
			return true;
		}

		public static bool IsZero(this CornerRadius corner)
		{
			return corner.TopLeft.IsZero() && corner.TopRight.IsZero() && corner.BottomRight.IsZero() && corner.BottomLeft.IsZero();
		}

		public static bool IsUniform(this CornerRadius corner)
		{
			double topLeft = corner.TopLeft;
			return topLeft.IsCloseTo(corner.TopRight) && topLeft.IsCloseTo(corner.BottomLeft) && topLeft.IsCloseTo(corner.BottomRight);
		}

		public static Rect Deflate(this Rect rect, Thickness thick)
		{
			return new Rect(rect.Left + thick.Left, rect.Top + thick.Top, Math.Max(0.0, rect.Width - thick.Left - thick.Right), Math.Max(0.0, rect.Height - thick.Top - thick.Bottom));
		}

		public static Rect Inflate(this Rect rect, Thickness thick)
		{
			return new Rect(rect.Left - thick.Left, rect.Top - thick.Top, Math.Max(0.0, rect.Width + thick.Left + thick.Right), Math.Max(0.0, rect.Height + thick.Top + thick.Bottom));
		}

		public static bool IsOpaqueSolidColorBrush(this Brush brush)
		{
			SolidColorBrush obj = brush as SolidColorBrush;
			return ((int?)((obj != null) ? new byte?(obj.Color.A) : null)).GetValueOrDefault() == 255;
		}

		public static bool IsEqualTo(this Brush brush, Brush otherBrush)
		{
			if (brush.GetType() != otherBrush.GetType())
			{
				return false;
			}
			if (brush == otherBrush)
			{
				return true;
			}
			SolidColorBrush solidColorBrush = brush as SolidColorBrush;
			SolidColorBrush solidColorBrush2 = otherBrush as SolidColorBrush;
			if (solidColorBrush != null && solidColorBrush2 != null)
			{
				return solidColorBrush.Color == solidColorBrush2.Color && solidColorBrush.Opacity.IsCloseTo(solidColorBrush2.Opacity);
			}
			LinearGradientBrush linearGradientBrush = brush as LinearGradientBrush;
			LinearGradientBrush linearGradientBrush2 = otherBrush as LinearGradientBrush;
			if (linearGradientBrush != null && linearGradientBrush2 != null)
			{
				bool flag = linearGradientBrush.ColorInterpolationMode == linearGradientBrush2.ColorInterpolationMode && linearGradientBrush.EndPoint == linearGradientBrush2.EndPoint && linearGradientBrush.MappingMode == linearGradientBrush2.MappingMode && linearGradientBrush.Opacity.IsCloseTo(linearGradientBrush2.Opacity) && linearGradientBrush.StartPoint == linearGradientBrush2.StartPoint && linearGradientBrush.SpreadMethod == linearGradientBrush2.SpreadMethod && linearGradientBrush.GradientStops.Count == linearGradientBrush2.GradientStops.Count;
				if (!flag)
				{
					return false;
				}
				for (int i = 0; i < linearGradientBrush.GradientStops.Count; i++)
				{
					flag = linearGradientBrush.GradientStops[i].Color == linearGradientBrush2.GradientStops[i].Color && linearGradientBrush.GradientStops[i].Offset.IsCloseTo(linearGradientBrush2.GradientStops[i].Offset);
					if (!flag)
					{
						break;
					}
				}
				return flag;
			}
			RadialGradientBrush radialGradientBrush = brush as RadialGradientBrush;
			RadialGradientBrush radialGradientBrush2 = otherBrush as RadialGradientBrush;
			if (radialGradientBrush != null && radialGradientBrush2 != null)
			{
				bool flag2 = radialGradientBrush.ColorInterpolationMode == radialGradientBrush2.ColorInterpolationMode && radialGradientBrush.GradientOrigin == radialGradientBrush2.GradientOrigin && radialGradientBrush.MappingMode == radialGradientBrush2.MappingMode && radialGradientBrush.Opacity.IsCloseTo(radialGradientBrush2.Opacity) && radialGradientBrush.RadiusX.IsCloseTo(radialGradientBrush2.RadiusX) && radialGradientBrush.RadiusY.IsCloseTo(radialGradientBrush2.RadiusY) && radialGradientBrush.SpreadMethod == radialGradientBrush2.SpreadMethod && radialGradientBrush.GradientStops.Count == radialGradientBrush2.GradientStops.Count;
				if (!flag2)
				{
					return false;
				}
				for (int j = 0; j < radialGradientBrush.GradientStops.Count; j++)
				{
					flag2 = radialGradientBrush.GradientStops[j].Color == radialGradientBrush2.GradientStops[j].Color && radialGradientBrush.GradientStops[j].Offset.IsCloseTo(radialGradientBrush2.GradientStops[j].Offset);
					if (!flag2)
					{
						break;
					}
				}
				return flag2;
			}
			ImageBrush imageBrush = brush as ImageBrush;
			ImageBrush imageBrush2 = otherBrush as ImageBrush;
			if (imageBrush != null && imageBrush2 != null)
			{
				return imageBrush.AlignmentX == imageBrush2.AlignmentX && imageBrush.AlignmentY == imageBrush2.AlignmentY && imageBrush.Opacity.IsCloseTo(imageBrush2.Opacity) && imageBrush.Stretch == imageBrush2.Stretch && imageBrush.TileMode == imageBrush2.TileMode && imageBrush.Viewbox == imageBrush2.Viewbox && imageBrush.ViewboxUnits == imageBrush2.ViewboxUnits && imageBrush.Viewport == imageBrush2.Viewport && imageBrush.ViewportUnits == imageBrush2.ViewportUnits && imageBrush.ImageSource == imageBrush2.ImageSource;
			}
			return false;
		}
	}
}
