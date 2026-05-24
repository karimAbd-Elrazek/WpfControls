using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Xaml.Behaviors;

namespace WpfThemes.Behaviours
{
	public sealed class IgnoreMouseWheelIfListBoxScrolledBehavior : Behavior<UIElement>
	{
		protected override void OnAttached()
		{
			base.OnAttached();
			base.AssociatedObject.PreviewMouseWheel += AssociatedObject_PreviewMouseWheel;
		}

		protected override void OnDetaching()
		{
			base.AssociatedObject.PreviewMouseWheel -= AssociatedObject_PreviewMouseWheel;
			base.OnDetaching();
		}

		private void AssociatedObject_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
		{
			ListBox listBox = e.Source as ListBox;
			if (listBox == null)
			{
				return;
			}
			Border border = VisualTreeHelper.GetChild(listBox, 0) as Border;
			if (border != null)
			{
				ScrollViewer scrollViewer = VisualTreeHelper.GetChild(border, 0) as ScrollViewer;
				if (scrollViewer != null && ((scrollViewer.VerticalOffset == 0.0 && e.Delta > 0) || (Math.Abs(scrollViewer.VerticalOffset - scrollViewer.ScrollableHeight) < 0.1 && e.Delta < 0)))
				{
					e.Handled = true;
					MouseWheelEventArgs e2 = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
					{
						RoutedEvent = UIElement.MouseWheelEvent
					};
					base.AssociatedObject.RaiseEvent(e2);
				}
			}
		}
	}
}
