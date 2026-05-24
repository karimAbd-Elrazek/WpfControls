using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace WpfThemes.Controls
{
	public static class ListBoxAssist
	{
		public static readonly DependencyProperty IsToggleProperty;

		public static readonly DependencyProperty ListBoxItemPaddingProperty;

		static ListBoxAssist()
		{
			IsToggleProperty = DependencyProperty.RegisterAttached("IsToggle", typeof(bool), typeof(ListBoxAssist), new FrameworkPropertyMetadata(false));
			ListBoxItemPaddingProperty = DependencyProperty.RegisterAttached("ListBoxItemPadding", typeof(Thickness), typeof(ListBoxAssist), new PropertyMetadata(default(Thickness)));
			EventManager.RegisterClassHandler(typeof(ListBox), UIElement.PreviewMouseLeftButtonDownEvent, new MouseButtonEventHandler(ListBoxMouseButtonEvent));
		}

		private static void ListBoxMouseButtonEvent(object sender, MouseButtonEventArgs mouseButtonEventArgs)
		{
			UIElement uIElement = (UIElement)sender;
			if (!GetIsToggle(uIElement))
			{
				return;
			}
			Point position = mouseButtonEventArgs.GetPosition(uIElement);
			HitTestResult hitTestResult = VisualTreeHelper.HitTest(uIElement, position);
			if (hitTestResult == null)
			{
				return;
			}
			ListBoxItem listBoxItem = null;
			Ripple ripple = null;
			foreach (DependencyObject item in hitTestResult.VisualHit.GetVisualAncestry().TakeWhile((DependencyObject _) => listBoxItem == null))
			{
				listBoxItem = item as ListBoxItem;
				if (ripple == null)
				{
					ripple = item as Ripple;
				}
			}
			if (listBoxItem != null)
			{
				listBoxItem.SetCurrentValue(ListBoxItem.IsSelectedProperty, !listBoxItem.IsSelected);
				mouseButtonEventArgs.Handled = true;
				if (ripple != null && listBoxItem.IsSelected)
				{
					ripple.RaiseEvent(new MouseButtonEventArgs(mouseButtonEventArgs.MouseDevice, mouseButtonEventArgs.Timestamp, mouseButtonEventArgs.ChangedButton)
					{
						RoutedEvent = UIElement.PreviewMouseLeftButtonDownEvent,
						Source = ripple
					});
				}
			}
		}

		public static void SetIsToggle(DependencyObject element, bool value)
		{
			element.SetValue(IsToggleProperty, value);
		}

		public static bool GetIsToggle(DependencyObject element)
		{
			return (bool)element.GetValue(IsToggleProperty);
		}

		public static void SetListBoxItemPadding(DependencyObject element, Thickness value)
		{
			element.SetValue(ListBoxItemPaddingProperty, value);
		}

		public static Thickness GetListBoxItemPadding(DependencyObject element)
		{
			return (Thickness)element.GetValue(ListBoxItemPaddingProperty);
		}
	}
}
