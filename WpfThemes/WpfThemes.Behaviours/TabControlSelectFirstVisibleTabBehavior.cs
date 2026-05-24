using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Xaml.Behaviors;

namespace WpfThemes.Behaviours
{
	internal class TabControlSelectFirstVisibleTabBehavior : Behavior<TabControl>
	{
		protected override void OnAttached()
		{
			base.AssociatedObject.SelectionChanged += OnSelectionChanged;
		}

		private void OnSelectionChanged(object sender, SelectionChangedEventArgs args)
		{
			List<TabItem> list = base.AssociatedObject.Items.Cast<TabItem>().ToList();
			TabItem tabItem = base.AssociatedObject.SelectedItem as TabItem;
			if (tabItem == null || tabItem.Visibility != 0)
			{
				TabItem tabItem2 = list.FirstOrDefault((TabItem t) => t.Visibility == Visibility.Visible);
				if (tabItem2 != null)
				{
					base.AssociatedObject.SelectedIndex = list.IndexOf(tabItem2);
				}
				else
				{
					base.AssociatedObject.SelectedItem = null;
				}
			}
		}

		protected override void OnDetaching()
		{
			base.AssociatedObject.SelectionChanged -= OnSelectionChanged;
		}
	}
}
