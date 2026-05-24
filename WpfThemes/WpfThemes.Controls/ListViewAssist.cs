using System.Windows;

namespace WpfThemes.Controls
{
	public static class ListViewAssist
	{
		public static readonly DependencyProperty ListViewItemPaddingProperty = DependencyProperty.RegisterAttached("ListViewItemPadding", typeof(Thickness), typeof(ListViewAssist), new FrameworkPropertyMetadata(new Thickness(8.0, 8.0, 8.0, 8.0), FrameworkPropertyMetadataOptions.Inherits));

		public static void SetListViewItemPadding(DependencyObject element, Thickness value)
		{
			element.SetValue(ListViewItemPaddingProperty, value);
		}

		public static Thickness GetListViewItemPadding(DependencyObject element)
		{
			return (Thickness)element.GetValue(ListViewItemPaddingProperty);
		}
	}
}
