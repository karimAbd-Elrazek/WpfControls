using System.Windows;

namespace WpfThemes.Controls
{
	public static class ToggleButtonAssist
	{
		private static readonly DependencyPropertyKey HasOnContentPropertyKey = DependencyProperty.RegisterAttachedReadOnly("HasOnContent", typeof(bool), typeof(ToggleButtonAssist), new PropertyMetadata(false));

		public static readonly DependencyProperty HasOnContentProperty = HasOnContentPropertyKey.DependencyProperty;

		public static readonly DependencyProperty OnContentProperty = DependencyProperty.RegisterAttached("OnContent", typeof(object), typeof(ToggleButtonAssist), new PropertyMetadata(null, OnContentPropertyChangedCallback));

		public static readonly DependencyProperty OnContentTemplateProperty = DependencyProperty.RegisterAttached("OnContentTemplate", typeof(DataTemplate), typeof(ToggleButtonAssist), new PropertyMetadata((object)null));

		private static void SetHasOnContent(DependencyObject element, object value)
		{
			element.SetValue(HasOnContentPropertyKey, value);
		}

		public static bool GetHasOnContent(DependencyObject element)
		{
			return (bool)element.GetValue(HasOnContentProperty);
		}

		private static void OnContentPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
		{
			SetHasOnContent(dependencyObject, dependencyPropertyChangedEventArgs.NewValue != null);
		}

		public static void SetOnContent(DependencyObject element, object value)
		{
			element.SetValue(OnContentProperty, value);
		}

		public static object GetOnContent(DependencyObject element)
		{
			return element.GetValue(OnContentProperty);
		}

		public static void SetOnContentTemplate(DependencyObject element, DataTemplate value)
		{
			element.SetValue(OnContentTemplateProperty, value);
		}

		public static DataTemplate GetOnContentTemplate(DependencyObject element)
		{
			return (DataTemplate)element.GetValue(OnContentTemplateProperty);
		}
	}
}
