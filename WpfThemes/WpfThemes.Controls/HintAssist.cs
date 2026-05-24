using System.Windows;

namespace WpfThemes.Controls
{
	public static class HintAssist
	{
		public static readonly DependencyProperty IsFloatingProperty = DependencyProperty.RegisterAttached("IsFloating", typeof(bool), typeof(HintAssist), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

		public static readonly DependencyProperty FloatingScaleProperty = DependencyProperty.RegisterAttached("FloatingScale", typeof(double), typeof(HintAssist), new FrameworkPropertyMetadata(0.74, FrameworkPropertyMetadataOptions.Inherits));

		public static readonly DependencyProperty FloatingOffsetProperty = DependencyProperty.RegisterAttached("FloatingOffset", typeof(Point), typeof(HintAssist), new FrameworkPropertyMetadata(new Point(1.0, -18.0), FrameworkPropertyMetadataOptions.Inherits));

		public static readonly DependencyProperty HintProperty = DependencyProperty.RegisterAttached("Hint", typeof(object), typeof(HintAssist), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

		public static readonly DependencyProperty HintOpacityProperty = DependencyProperty.RegisterAttached("HintOpacity", typeof(double), typeof(HintAssist), new PropertyMetadata(0.56));

		public static bool GetIsFloating(DependencyObject element)
		{
			return (bool)element.GetValue(IsFloatingProperty);
		}

		public static void SetIsFloating(DependencyObject element, bool value)
		{
			element.SetValue(IsFloatingProperty, value);
		}

		public static double GetFloatingScale(DependencyObject element)
		{
			return (double)element.GetValue(FloatingScaleProperty);
		}

		public static void SetFloatingScale(DependencyObject element, double value)
		{
			element.SetValue(FloatingScaleProperty, value);
		}

		public static Point GetFloatingOffset(DependencyObject element)
		{
			return (Point)element.GetValue(FloatingOffsetProperty);
		}

		public static void SetFloatingOffset(DependencyObject element, Point value)
		{
			element.SetValue(FloatingOffsetProperty, value);
		}

		public static void SetHint(DependencyObject element, object value)
		{
			element.SetValue(HintProperty, value);
		}

		public static object GetHint(DependencyObject element)
		{
			return element.GetValue(HintProperty);
		}

		public static double GetHintOpacityProperty(DependencyObject element)
		{
			return (double)element.GetValue(HintOpacityProperty);
		}

		public static void SetHintOpacity(DependencyObject element, double value)
		{
			element.SetValue(HintOpacityProperty, value);
		}
	}
}
