using System.Windows;

namespace WpfThemes.Transitions.AttachedBehaviors
{
	public class FreezeHelper
	{
		public static readonly DependencyProperty FreezeProperty = DependencyProperty.RegisterAttached("Freeze", typeof(bool), typeof(FreezeHelper), new PropertyMetadata(false, OnFreezePropertyChanged));

		private static void OnFreezePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			Freezable freezable = d as Freezable;
			if (freezable != null && true.Equals(e.NewValue) && freezable.CanFreeze)
			{
				freezable.Freeze();
			}
		}

		public static void SetFreeze(DependencyObject element, bool value)
		{
			element.SetValue(FreezeProperty, value);
		}

		public static bool GetFreeze(DependencyObject element)
		{
			return (bool)element.GetValue(FreezeProperty);
		}
	}
}
