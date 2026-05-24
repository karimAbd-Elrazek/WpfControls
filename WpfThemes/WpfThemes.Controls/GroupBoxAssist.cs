using System.Windows;

namespace WpfThemes.Controls
{
	public static class GroupBoxAssist
	{
		public static readonly DependencyProperty SimpleHeaderHorizontalAlignmentProperty = DependencyProperty.RegisterAttached("SimpleHeaderHorizontalAlignment", typeof(HorizontalAlignment), typeof(GroupBoxAssist), new PropertyMetadata(HorizontalAlignment.Left));

		public static void SetSimpleHeaderHorizontalAlignment(DependencyObject element, HorizontalAlignment value)
		{
			element.SetValue(SimpleHeaderHorizontalAlignmentProperty, value);
		}

		public static HorizontalAlignment GetSimpleHeaderHorizontalAlignment(DependencyObject element)
		{
			return (HorizontalAlignment)element.GetValue(SimpleHeaderHorizontalAlignmentProperty);
		}
	}
}
