using System.Windows;

namespace WpfThemes.Controls
{
	public static class ExpanderAssist
	{
		public static readonly DependencyProperty UpDownHeaderPaddingProperty = DependencyProperty.RegisterAttached("UpDownHeaderPadding", typeof(Thickness), typeof(ExpanderAssist), new PropertyMetadata(default(Thickness)));

		public static readonly DependencyProperty LeftRightHeaderPaddingProperty = DependencyProperty.RegisterAttached("LeftRightHeaderPadding", typeof(Thickness), typeof(ExpanderAssist), new PropertyMetadata(default(Thickness)));

		public static void SetUpDownHeaderPadding(DependencyObject element, Thickness value)
		{
			element.SetValue(UpDownHeaderPaddingProperty, value);
		}

		public static Thickness GetUpDownHeaderPadding(DependencyObject element)
		{
			return (Thickness)element.GetValue(UpDownHeaderPaddingProperty);
		}

		public static void SetLeftRightHeaderPadding(DependencyObject element, Thickness value)
		{
			element.SetValue(LeftRightHeaderPaddingProperty, value);
		}

		public static Thickness GetLeftRightHeaderPadding(DependencyObject element)
		{
			return (Thickness)element.GetValue(LeftRightHeaderPaddingProperty);
		}
	}
}
