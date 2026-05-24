using System.Reflection;
using System.Windows;
using System.Windows.Media;

namespace WpfThemes.Controls
{
	internal static class DpiHelper
	{
		private static readonly int DpiX;

		private static readonly int DpiY;

		private const double StandardDpiX = 96.0;

		private const double StandardDpiY = 96.0;

		static DpiHelper()
		{
			PropertyInfo property = typeof(SystemParameters).GetProperty("DpiX", BindingFlags.Static | BindingFlags.NonPublic);
			PropertyInfo property2 = typeof(SystemParameters).GetProperty("Dpi", BindingFlags.Static | BindingFlags.NonPublic);
			DpiX = (int)property.GetValue(null, null);
			DpiY = (int)property2.GetValue(null, null);
		}

		public static double TransformToDeviceY(Visual visual, double y)
		{
			PresentationSource presentationSource = PresentationSource.FromVisual(visual);
			if (((presentationSource != null) ? presentationSource.CompositionTarget : null) != null)
			{
				return y * presentationSource.CompositionTarget.TransformToDevice.M22;
			}
			return TransformToDeviceY(y);
		}

		public static double TransformToDeviceX(Visual visual, double x)
		{
			PresentationSource presentationSource = PresentationSource.FromVisual(visual);
			if (((presentationSource != null) ? presentationSource.CompositionTarget : null) != null)
			{
				return x * presentationSource.CompositionTarget.TransformToDevice.M11;
			}
			return TransformToDeviceX(x);
		}

		public static double TransformToDeviceY(double y)
		{
			return y * (double)DpiY / 96.0;
		}

		public static double TransformToDeviceX(double x)
		{
			return x * (double)DpiX / 96.0;
		}
	}
}
