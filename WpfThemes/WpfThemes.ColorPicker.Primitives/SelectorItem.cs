using System.Windows;
using System.Windows.Controls;

namespace WpfThemes.ColorPicker.Primitives
{
	public class SelectorItem : ContentControl
	{
		public static readonly DependencyProperty IsSelectedProperty;

		public static readonly RoutedEvent SelectedEvent;

		public static readonly RoutedEvent UnselectedEvent;

		public bool IsSelected
		{
			get
			{
				return (bool)GetValue(IsSelectedProperty);
			}
			set
			{
				SetValue(IsSelectedProperty, value);
			}
		}

		internal Selector ParentSelector
		{
			get
			{
				return ItemsControl.ItemsControlFromItemContainer(this) as Selector;
			}
		}

		static SelectorItem()
		{
			IsSelectedProperty = DependencyProperty.Register("IsSelected", typeof(bool), typeof(SelectorItem), new UIPropertyMetadata(false, OnIsSelectedChanged));
			SelectedEvent = Selector.SelectedEvent.AddOwner(typeof(SelectorItem));
			UnselectedEvent = Selector.UnSelectedEvent.AddOwner(typeof(SelectorItem));
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SelectorItem), new FrameworkPropertyMetadata(typeof(SelectorItem)));
		}

		private static void OnIsSelectedChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
		{
			SelectorItem selectorItem = o as SelectorItem;
			if (selectorItem != null)
			{
				selectorItem.OnIsSelectedChanged((bool)e.OldValue, (bool)e.NewValue);
			}
		}

		protected virtual void OnIsSelectedChanged(bool oldValue, bool newValue)
		{
			RaiseEvent(newValue ? new RoutedEventArgs(Selector.SelectedEvent, this) : new RoutedEventArgs(Selector.UnSelectedEvent, this));
		}
	}
}
