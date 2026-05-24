using System;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace WpfThemes.ColorPicker.Core.Utilities
{
	internal static class TreeHelper
	{
		public static DependencyObject GetParent(DependencyObject element)
		{
			return GetParent(element, true);
		}

		private static DependencyObject GetParent(DependencyObject element, bool recurseIntoPopup)
		{
			if (recurseIntoPopup)
			{
				Popup popup = element as Popup;
				if (popup != null && popup.PlacementTarget != null)
				{
					return popup.PlacementTarget;
				}
			}
			Visual visual = element as Visual;
			DependencyObject dependencyObject = ((visual == null) ? null : VisualTreeHelper.GetParent(visual));
			if (dependencyObject == null)
			{
				FrameworkElement frameworkElement = element as FrameworkElement;
				if (frameworkElement != null)
				{
					dependencyObject = frameworkElement.Parent;
					if (dependencyObject == null)
					{
						dependencyObject = frameworkElement.TemplatedParent;
					}
				}
				else
				{
					FrameworkContentElement frameworkContentElement = element as FrameworkContentElement;
					if (frameworkContentElement != null)
					{
						dependencyObject = frameworkContentElement.Parent;
						if (dependencyObject == null)
						{
							dependencyObject = frameworkContentElement.TemplatedParent;
						}
					}
				}
			}
			return dependencyObject;
		}

		public static T FindParent<T>(DependencyObject startingObject) where T : DependencyObject
		{
			return FindParent<T>(startingObject, false, null);
		}

		public static T FindParent<T>(DependencyObject startingObject, bool checkStartingObject) where T : DependencyObject
		{
			return FindParent<T>(startingObject, checkStartingObject, null);
		}

		public static T FindParent<T>(DependencyObject startingObject, bool checkStartingObject, Func<T, bool> additionalCheck) where T : DependencyObject
		{
			for (DependencyObject dependencyObject = (checkStartingObject ? startingObject : GetParent(startingObject, true)); dependencyObject != null; dependencyObject = GetParent(dependencyObject, true))
			{
				T val = dependencyObject as T;
				if (val != null)
				{
					if (additionalCheck == null)
					{
						return val;
					}
					if (additionalCheck(val))
					{
						return val;
					}
				}
			}
			return null;
		}

		public static T FindChild<T>(DependencyObject parent) where T : DependencyObject
		{
			return FindChild<T>(parent, null);
		}

		public static T FindChild<T>(DependencyObject parent, Func<T, bool> additionalCheck) where T : DependencyObject
		{
			int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
			for (int i = 0; i < childrenCount; i++)
			{
				T val = VisualTreeHelper.GetChild(parent, i) as T;
				if (val != null)
				{
					if (additionalCheck == null)
					{
						return val;
					}
					if (additionalCheck(val))
					{
						return val;
					}
				}
			}
			for (int j = 0; j < childrenCount; j++)
			{
				T val = FindChild(VisualTreeHelper.GetChild(parent, j), additionalCheck);
				if (val != null)
				{
					return val;
				}
			}
			return null;
		}

		public static bool IsDescendantOf(DependencyObject element, DependencyObject parent)
		{
			return IsDescendantOf(element, parent, true);
		}

		public static bool IsDescendantOf(DependencyObject element, DependencyObject parent, bool recurseIntoPopup)
		{
			while (element != null)
			{
				if (element == parent)
				{
					return true;
				}
				element = GetParent(element, recurseIntoPopup);
			}
			return false;
		}
	}
}
