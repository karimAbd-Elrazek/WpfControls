using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media.Animation;
using Microsoft.Xaml.Behaviors;

namespace WpfThemes.Behaviours
{
	internal class StylizedBehaviors
	{
		public static readonly DependencyProperty BehaviorsProperty = DependencyProperty.RegisterAttached("Behaviors", typeof(StylizedBehaviorCollection), typeof(StylizedBehaviors), new FrameworkPropertyMetadata(null, OnPropertyChanged));

		private static readonly DependencyProperty OriginalBehaviorProperty = DependencyProperty.RegisterAttached("OriginalBehavior", typeof(Behavior), typeof(StylizedBehaviors), new UIPropertyMetadata(null));

		[Category("WpfThemes")]
		public static StylizedBehaviorCollection GetBehaviors(DependencyObject uie)
		{
			return (StylizedBehaviorCollection)uie.GetValue(BehaviorsProperty);
		}

		public static void SetBehaviors(DependencyObject uie, StylizedBehaviorCollection value)
		{
			uie.SetValue(BehaviorsProperty, value);
		}

		private static void OnPropertyChanged(DependencyObject dpo, DependencyPropertyChangedEventArgs e)
		{
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Expected O, but got Unknown
			FrameworkElement frameworkElement = dpo as FrameworkElement;
			if (frameworkElement == null)
			{
				return;
			}
			StylizedBehaviorCollection stylizedBehaviorCollection = e.NewValue as StylizedBehaviorCollection;
			StylizedBehaviorCollection stylizedBehaviorCollection2 = e.OldValue as StylizedBehaviorCollection;
			if (stylizedBehaviorCollection == stylizedBehaviorCollection2)
			{
				return;
			}
			BehaviorCollection behaviors = Interaction.GetBehaviors((DependencyObject)frameworkElement);
			frameworkElement.Unloaded -= FrameworkElementUnloaded;
			if (stylizedBehaviorCollection2 != null)
			{
				foreach (Behavior item in stylizedBehaviorCollection2)
				{
					int indexOf = GetIndexOf(behaviors, item);
					if (indexOf >= 0)
					{
						((FreezableCollection<Behavior>)(object)behaviors).RemoveAt(indexOf);
					}
				}
			}
			if (stylizedBehaviorCollection != null)
			{
				foreach (Behavior item2 in stylizedBehaviorCollection)
				{
					int indexOf2 = GetIndexOf(behaviors, item2);
					if (indexOf2 < 0)
					{
						Behavior val = (Behavior)((Animatable)(object)item2).Clone();
						SetOriginalBehavior((DependencyObject)(object)val, item2);
						((FreezableCollection<Behavior>)(object)behaviors).Add(val);
					}
				}
			}
			if (((FreezableCollection<Behavior>)(object)behaviors).Count > 0)
			{
				frameworkElement.Unloaded += FrameworkElementUnloaded;
			}
			frameworkElement.Dispatcher.ShutdownStarted += Dispatcher_ShutdownStarted;
		}

		private static void Dispatcher_ShutdownStarted(object sender, EventArgs e)
		{
		}

		private static void FrameworkElementUnloaded(object sender, RoutedEventArgs e)
		{
			FrameworkElement frameworkElement = sender as FrameworkElement;
			if (frameworkElement == null)
			{
				return;
			}
			BehaviorCollection behaviors = Interaction.GetBehaviors((DependencyObject)frameworkElement);
			foreach (Behavior item in (FreezableCollection<Behavior>)(object)behaviors)
			{
				item.Detach();
			}
			frameworkElement.Loaded += FrameworkElementLoaded;
		}

		private static void FrameworkElementLoaded(object sender, RoutedEventArgs e)
		{
			FrameworkElement frameworkElement = sender as FrameworkElement;
			if (frameworkElement == null)
			{
				return;
			}
			frameworkElement.Loaded -= FrameworkElementLoaded;
			BehaviorCollection behaviors = Interaction.GetBehaviors((DependencyObject)frameworkElement);
			foreach (Behavior item in (FreezableCollection<Behavior>)(object)behaviors)
			{
				item.Attach((DependencyObject)frameworkElement);
			}
		}

		private static int GetIndexOf(BehaviorCollection itemBehaviors, Behavior behavior)
		{
			int result = -1;
			Behavior originalBehavior = GetOriginalBehavior((DependencyObject)(object)behavior);
			for (int i = 0; i < ((FreezableCollection<Behavior>)(object)itemBehaviors).Count; i++)
			{
				Behavior val = ((FreezableCollection<Behavior>)(object)itemBehaviors)[i];
				if (val == behavior || val == originalBehavior)
				{
					result = i;
					break;
				}
				Behavior originalBehavior2 = GetOriginalBehavior((DependencyObject)(object)val);
				if (originalBehavior2 == behavior || originalBehavior2 == originalBehavior)
				{
					result = i;
					break;
				}
			}
			return result;
		}

		private static Behavior GetOriginalBehavior(DependencyObject obj)
		{
			object value = obj.GetValue(OriginalBehaviorProperty);
			return (Behavior)((value is Behavior) ? value : null);
		}

		private static void SetOriginalBehavior(DependencyObject obj, Behavior value)
		{
			obj.SetValue(OriginalBehaviorProperty, value);
		}
	}
}
