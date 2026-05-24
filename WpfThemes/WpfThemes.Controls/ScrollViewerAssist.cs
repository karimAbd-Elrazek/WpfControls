using System.Windows;
using System.Windows.Controls;

namespace WpfThemes.Controls
{
	internal static class ScrollViewerAssist
	{
		public static readonly DependencyProperty HorizontalOffsetProperty = DependencyProperty.RegisterAttached("SyncHorizontalOffset", typeof(double), typeof(ScrollViewerAssist), new PropertyMetadata(0.0, OnSyncHorizontalOffsetChanged));

		private static void OnSyncHorizontalOffsetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ScrollViewer scrollViewer = d as ScrollViewer;
			if (scrollViewer != null)
			{
				scrollViewer.ScrollToHorizontalOffset((double)e.NewValue);
			}
		}

		public static void SetSyncHorizontalOffset(DependencyObject element, double value)
		{
			element.SetValue(HorizontalOffsetProperty, value);
		}

		public static double GetSyncHorizontalOffset(DependencyObject element)
		{
			return (double)element.GetValue(HorizontalOffsetProperty);
		}
	}
}
