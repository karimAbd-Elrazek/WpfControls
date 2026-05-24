using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace WpfThemes.Controls.Helpers
{
	public static class ButtonAssist
	{
		private static readonly Dictionary<Button, Color> InitBackgroundBrush = new Dictionary<Button, Color>();

		private static readonly Dictionary<Button, Color> InitForegroundBrush = new Dictionary<Button, Color>();

		private static readonly Dictionary<Button, Color> InitBorderBrush = new Dictionary<Button, Color>();

		public static readonly DependencyProperty AnimateMouseDurationProperty = DependencyProperty.RegisterAttached("AnimateMouseDuration", typeof(double), typeof(ButtonAssist), new PropertyMetadata(350.0));

		public static readonly DependencyProperty AnimateMouseOverProperty = DependencyProperty.RegisterAttached("AnimateMouseOver", typeof(bool), typeof(ButtonAssist), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender, AnimateMouseOverChangedCallback));

		public static void SetAnimateMouseDuration(DependencyObject element, double value)
		{
			element.SetValue(AnimateMouseDurationProperty, value);
		}

		public static double GetAnimateMouseDuration(DependencyObject element)
		{
			return (double)element.GetValue(AnimateMouseDurationProperty);
		}

		public static void SetAnimateMouseOver(DependencyObject element, bool value)
		{
			element.SetValue(AnimateMouseOverProperty, value);
		}

		public static bool GetAnimateMouseOver(DependencyObject element)
		{
			return (bool)element.GetValue(AnimateMouseOverProperty);
		}

		public static void ClearInitLists()
		{
			InitBackgroundBrush.Clear();
			InitBorderBrush.Clear();
			InitForegroundBrush.Clear();
		}

		private static void AnimateMouseOverChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			Button button = d as Button;
			if (button != null)
			{
				if ((bool)e.NewValue)
				{
					button.MouseEnter += ButtonOnMouseEnter;
					button.MouseLeave += ButtonOnMouseLeave;
				}
				else
				{
					button.MouseEnter -= ButtonOnMouseEnter;
					button.MouseLeave -= ButtonOnMouseLeave;
				}
			}
		}

		private static void ButtonOnMouseEnter(object sender, MouseEventArgs e)
		{
			Button button = sender as Button;
			if (button == null || button.Parent is WindowCommands)
			{
				return;
			}
			SolidColorBrush solidColorBrush = button.Background as SolidColorBrush;
			if (solidColorBrush == null)
			{
				return;
			}
			SolidColorBrush solidColorBrush2 = button.Foreground as SolidColorBrush;
			if (solidColorBrush2 == null)
			{
				return;
			}
			SolidColorBrush solidColorBrush3 = button.BorderBrush as SolidColorBrush;
			if (solidColorBrush3 == null)
			{
				return;
			}
			double value = (double)button.GetValue(AnimateMouseDurationProperty);
			Window window = Window.GetWindow(button);
			if (window == null)
			{
				return;
			}
			SolidColorBrush solidColorBrush4 = window.Resources["ButtonHoverBackgroundBrush"] as SolidColorBrush;
			if (solidColorBrush4 == null)
			{
				return;
			}
			SolidColorBrush solidColorBrush5 = window.Resources["ButtonHoverForegroundBrush"] as SolidColorBrush;
			if (solidColorBrush5 == null)
			{
				return;
			}
			SolidColorBrush solidColorBrush6 = window.Resources["ButtonHoverBorderBrush"] as SolidColorBrush;
			if (solidColorBrush6 != null)
			{
				if (!InitBackgroundBrush.ContainsKey(button))
				{
					InitBackgroundBrush.Add(button, solidColorBrush.Color);
				}
				if (!InitForegroundBrush.ContainsKey(button))
				{
					InitForegroundBrush.Add(button, solidColorBrush2.Color);
				}
				if (!InitBorderBrush.ContainsKey(button))
				{
					InitBorderBrush.Add(button, solidColorBrush3.Color);
				}
				button.Background = new SolidColorBrush(solidColorBrush.Color);
				ColorAnimation animation = new ColorAnimation(solidColorBrush.Color, solidColorBrush4.Color, new Duration(TimeSpan.FromMilliseconds(value)));
				button.Background.BeginAnimation(SolidColorBrush.ColorProperty, animation);
				button.Foreground = new SolidColorBrush(solidColorBrush2.Color);
				ColorAnimation animation2 = new ColorAnimation(solidColorBrush2.Color, solidColorBrush5.Color, new Duration(TimeSpan.FromMilliseconds(value)));
				button.Foreground.BeginAnimation(SolidColorBrush.ColorProperty, animation2);
				button.BorderBrush = new SolidColorBrush(solidColorBrush3.Color);
				ColorAnimation animation3 = new ColorAnimation(solidColorBrush3.Color, solidColorBrush6.Color, new Duration(TimeSpan.FromMilliseconds(value)));
				button.BorderBrush.BeginAnimation(SolidColorBrush.ColorProperty, animation3);
			}
		}

		private static void ButtonOnMouseLeave(object sender, MouseEventArgs e)
		{
			Button button = sender as Button;
			if (button == null || button.Parent is WindowCommands || !InitBackgroundBrush.ContainsKey(button) || !InitForegroundBrush.ContainsKey(button))
			{
				return;
			}
			double value = (double)button.GetValue(AnimateMouseDurationProperty);
			Window window = Window.GetWindow(button);
			if (window == null)
			{
				return;
			}
			object obj = window.Resources["ButtonAccentBackgroundBrush"];
			SolidColorBrush accentBackgroundBrush = obj as SolidColorBrush;
			if (accentBackgroundBrush == null)
			{
				return;
			}
			obj = window.Resources["ButtonAccentForegroundBrush"];
			SolidColorBrush foregroundBrush = obj as SolidColorBrush;
			if (foregroundBrush == null)
			{
				return;
			}
			obj = window.Resources["ButtonAccentBorderBrush"];
			SolidColorBrush accentBorderBrush = obj as SolidColorBrush;
			if (accentBorderBrush == null)
			{
				return;
			}
			button.Background = new SolidColorBrush(((SolidColorBrush)button.Background).Color);
			ColorAnimation colorAnimation = new ColorAnimation(((SolidColorBrush)button.Background).Color, InitBackgroundBrush[button], new Duration(TimeSpan.FromMilliseconds(value)));
			colorAnimation.Completed += delegate
			{
				if (!InitBackgroundBrush.ContainsKey(button) || (InitBackgroundBrush.ContainsKey(button) && InitBackgroundBrush[button] == accentBackgroundBrush.Color))
				{
					button.SetResourceReference(Control.BackgroundProperty, "ButtonAccentBackgroundBrush");
				}
			};
			button.Background.BeginAnimation(SolidColorBrush.ColorProperty, colorAnimation);
			button.Foreground = new SolidColorBrush(((SolidColorBrush)button.Foreground).Color);
			ColorAnimation colorAnimation2 = new ColorAnimation(((SolidColorBrush)button.Foreground).Color, InitForegroundBrush[button], new Duration(TimeSpan.FromMilliseconds(value)));
			colorAnimation2.Completed += delegate
			{
				if (!InitForegroundBrush.ContainsKey(button) || (InitForegroundBrush.ContainsKey(button) && InitForegroundBrush[button] == foregroundBrush.Color))
				{
					button.SetResourceReference(Control.ForegroundProperty, "ButtonAccentForegroundBrush");
				}
			};
			button.Foreground.BeginAnimation(SolidColorBrush.ColorProperty, colorAnimation2);
			button.BorderBrush = new SolidColorBrush(((SolidColorBrush)button.BorderBrush).Color);
			ColorAnimation colorAnimation3 = new ColorAnimation(((SolidColorBrush)button.BorderBrush).Color, InitBorderBrush[button], new Duration(TimeSpan.FromMilliseconds(value)));
			colorAnimation3.Completed += delegate
			{
				if (!InitBorderBrush.ContainsKey(button) || (InitBorderBrush.ContainsKey(button) && InitBorderBrush[button] == accentBorderBrush.Color))
				{
					button.SetResourceReference(Control.BorderBrushProperty, "ButtonAccentBorderBrush");
				}
			};
			button.BorderBrush.BeginAnimation(SolidColorBrush.ColorProperty, colorAnimation3);
		}
	}
}
