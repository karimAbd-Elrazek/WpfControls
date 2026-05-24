using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using WpfThemes.Transitions.AttachedBehaviors;
using WpfThemes.Transitions.Extensions;

namespace WpfThemes.Transitions
{
	public class Transitions
	{
		public static readonly DependencyProperty BlurProperty = DependencyProperty.RegisterAttached("Blur", typeof(IBlurParams), typeof(Transitions), new PropertyMetadata(null, OnBlurParamsChanged));

		public static readonly DependencyProperty LayoutScaleProperty = DependencyProperty.RegisterAttached("LayoutScale", typeof(IScaleParams), typeof(Transitions), new PropertyMetadata(null, OnLayoutScaleParamsChanged));

		public static readonly DependencyProperty MarginProperty = DependencyProperty.RegisterAttached("Margin", typeof(MarginParamsExtension), typeof(Transitions), new PropertyMetadata(null, OnMarginParamsChanged));

		public static readonly DependencyProperty OpacityProperty = DependencyProperty.RegisterAttached("Opacity", typeof(IOpacityParams), typeof(Transitions), new PropertyMetadata(null, OnOpacityChanged));

		public static readonly DependencyProperty TranslateProperty = DependencyProperty.RegisterAttached("Translate", typeof(ITranslateParams), typeof(Transitions), new PropertyMetadata(null, OnTranslateParamsChanged));

		public static readonly DependencyProperty VisibilityProperty = DependencyProperty.RegisterAttached("Visibility", typeof(Visibility), typeof(Transitions), new PropertyMetadata(Visibility.Visible));

		public static void SetBlur(DependencyObject element, IBlurParams value)
		{
			element.SetValue(BlurProperty, value);
		}

		public static IBlurParams GetBlur(DependencyObject element)
		{
			return (IBlurParams)element.GetValue(BlurProperty);
		}

		private static void OnBlurParamsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			IBlurParams blurParams = e.OldValue as IBlurParams;
			IBlurParams blurParams2 = e.NewValue as IBlurParams;
			FrameworkElement frameworkElement = d as FrameworkElement;
			if (frameworkElement == null)
			{
				return;
			}
			if (blurParams != null)
			{
				frameworkElement.Loaded -= OnLoadedForTranslate;
				frameworkElement.DataContextChanged -= OnDataContextChangedForTranslate;
			}
			if (blurParams2 == null)
			{
				return;
			}
			if (HasFlag(blurParams2.TransitionOn, TransitionOn.Loaded))
			{
				frameworkElement.Loaded += OnLoadedForBlur;
				if (frameworkElement.IsLoaded())
				{
					OnLoadedForBlur(frameworkElement, null);
				}
			}
			if (HasFlag(blurParams2.TransitionOn, TransitionOn.DataContextChanged))
			{
				frameworkElement.DataContextChanged += OnDataContextChangedForBlur;
			}
			if (HasFlag(blurParams2.TransitionOn, TransitionOn.Visibility))
			{
				AddVisibilityChangedHandler(frameworkElement, OnVisibilityChangedForBlur);
			}
		}

		private static void OnVisibilityChangedForBlur(object sender, EventArgs e)
		{
			FrameworkElement frameworkElement = (FrameworkElement)((PropertyChangeNotifier)sender).PropertySource;
			Visibility visibility = GetVisibility(frameworkElement);
			if (visibility == Visibility.Visible)
			{
				frameworkElement.Visibility = Visibility.Visible;
			}
			DoBlurTansition(GetBlur(frameworkElement), frameworkElement, null, visibility);
		}

		private static void OnLoadedForBlur(object sender, RoutedEventArgs e)
		{
			FrameworkElement frameworkElement = (FrameworkElement)sender;
			DoBlurTansition(GetBlur(frameworkElement), frameworkElement, OnLoadedForBlur, null);
		}

		private static void OnDataContextChangedForBlur(object sender, DependencyPropertyChangedEventArgs e)
		{
			FrameworkElement frameworkElement = (FrameworkElement)sender;
			DoBlurTansition(GetBlur(frameworkElement), frameworkElement, null, null);
		}

		private static void DoBlurTansition(IBlurParams blurParams, FrameworkElement target, RoutedEventHandler onLoaded, Visibility? visibility)
		{
			bool flag = IsVisibilityHidden(visibility);
			BlurEffect effect = new BlurEffect
			{
				Radius = (flag ? blurParams.To : blurParams.From)
			};
			target.Effect = effect;
			if (onLoaded != null && HasFlag(blurParams.TransitionOn, TransitionOn.Once))
			{
				target.Loaded -= onLoaded;
			}
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				From = (flag ? blurParams.To : blurParams.From),
				To = (flag ? blurParams.From : blurParams.To),
				FillBehavior = blurParams.FillBehavior,
				BeginTime = TimeSpan.FromMilliseconds(blurParams.BeginTime),
				Duration = new Duration(TimeSpan.FromMilliseconds(blurParams.Duration)),
				EasingFunction = (flag ? (blurParams.ReverseEase ?? blurParams.Ease) : blurParams.Ease),
				AutoReverse = blurParams.AutoReverse
			};
			if (blurParams.RepeatBehavior == RepeatBehavior.Forever || blurParams.RepeatBehavior.HasDuration || (blurParams.RepeatBehavior.HasDuration && blurParams.RepeatBehavior.Count > 0.0))
			{
				doubleAnimation.RepeatBehavior = blurParams.RepeatBehavior;
			}
			if (blurParams.To == 0.0)
			{
				doubleAnimation.Completed += delegate
				{
					target.Effect = null;
				};
			}
			if (visibility.HasValue)
			{
				doubleAnimation.Completed += delegate
				{
					target.Visibility = visibility.Value;
				};
			}
			doubleAnimation.SetDesiredFrameRate(24);
			Storyboard storyboard = new Storyboard();
			storyboard.Children.Add(doubleAnimation);
			Storyboard.SetTarget(doubleAnimation, (BlurEffect)target.Effect);
			Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(BlurEffect.RadiusProperty));
			FreezeHelper.SetFreeze(storyboard, true);
			storyboard.Begin();
		}

		public static void SetLayoutScale(UIElement element, IScaleParams value)
		{
			element.SetValue(LayoutScaleProperty, value);
		}

		public static IScaleParams GetLayoutScale(UIElement element)
		{
			return (IScaleParams)element.GetValue(LayoutScaleProperty);
		}

		private static void OnLayoutScaleParamsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			IScaleParams scaleParams = e.OldValue as IScaleParams;
			IScaleParams scaleParams2 = e.NewValue as IScaleParams;
			FrameworkElement frameworkElement = d as FrameworkElement;
			if (frameworkElement == null)
			{
				return;
			}
			if (scaleParams != null)
			{
				frameworkElement.Loaded -= OnLoadedForScale;
				frameworkElement.DataContextChanged -= OnDataContextChangedForScale;
			}
			if (scaleParams2 == null)
			{
				return;
			}
			if (HasFlag(scaleParams2.TransitionOn, TransitionOn.Loaded))
			{
				frameworkElement.Loaded += OnLoadedForScale;
				if (frameworkElement.IsLoaded())
				{
					OnLoadedForScale(frameworkElement, null);
				}
			}
			if (HasFlag(scaleParams2.TransitionOn, TransitionOn.DataContextChanged))
			{
				frameworkElement.DataContextChanged += OnDataContextChangedForScale;
			}
			if (HasFlag(scaleParams2.TransitionOn, TransitionOn.Visibility))
			{
				AddVisibilityChangedHandler(frameworkElement, OnVisibilityChangedForScale);
			}
		}

		private static void OnVisibilityChangedForScale(object sender, EventArgs e)
		{
			FrameworkElement frameworkElement = (FrameworkElement)((PropertyChangeNotifier)sender).PropertySource;
			Visibility visibility = GetVisibility(frameworkElement);
			if (visibility == Visibility.Visible)
			{
				frameworkElement.Visibility = Visibility.Visible;
			}
			DoScaleTransition(GetLayoutScale(frameworkElement), frameworkElement, null, visibility);
		}

		private static void OnLoadedForScale(object sender, RoutedEventArgs e)
		{
			FrameworkElement frameworkElement = (FrameworkElement)sender;
			DoScaleTransition(GetLayoutScale(frameworkElement), frameworkElement, OnLoadedForBlur, null);
		}

		private static void OnDataContextChangedForScale(object sender, DependencyPropertyChangedEventArgs e)
		{
			FrameworkElement frameworkElement = (FrameworkElement)sender;
			DoScaleTransition(GetLayoutScale(frameworkElement), frameworkElement, null, null);
		}

		private static void DoScaleTransition(IScaleParams scaleParams, FrameworkElement target, RoutedEventHandler onLoaded, Visibility? visibility)
		{
			bool flag = IsVisibilityHidden(visibility);
			ScaleTransform scaleTransform = (ScaleTransform)(target.LayoutTransform = new ScaleTransform
			{
				ScaleX = (flag ? scaleParams.To.X : scaleParams.From.X),
				ScaleY = (flag ? scaleParams.To.Y : scaleParams.From.Y)
			});
			if (onLoaded != null && HasFlag(scaleParams.TransitionOn, TransitionOn.Once))
			{
				target.Loaded -= onLoaded;
			}
			if (Math.Abs(scaleParams.From.X - scaleParams.To.X) > 0.001)
			{
				DoubleAnimation animation = new DoubleAnimation
				{
					From = (flag ? scaleParams.To.X : scaleParams.From.X),
					To = (flag ? scaleParams.From.X : scaleParams.To.X),
					FillBehavior = scaleParams.FillBehavior,
					BeginTime = TimeSpan.FromMilliseconds(scaleParams.BeginTime),
					Duration = new Duration(TimeSpan.FromMilliseconds(scaleParams.Duration)),
					EasingFunction = (flag ? (scaleParams.ReverseEase ?? scaleParams.Ease) : scaleParams.Ease),
					AutoReverse = scaleParams.AutoReverse
				};
				animation.SetDesiredFrameRate(24);
				scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
			}
			if (Math.Abs(scaleParams.From.Y - scaleParams.To.Y) > 0.001)
			{
				DoubleAnimation animation2 = new DoubleAnimation
				{
					From = (flag ? scaleParams.To.Y : scaleParams.From.Y),
					To = (flag ? scaleParams.From.Y : scaleParams.To.Y),
					FillBehavior = scaleParams.FillBehavior,
					BeginTime = TimeSpan.FromMilliseconds(scaleParams.BeginTime),
					Duration = new Duration(TimeSpan.FromMilliseconds(scaleParams.Duration)),
					EasingFunction = (flag ? (scaleParams.ReverseEase ?? scaleParams.Ease) : scaleParams.Ease),
					AutoReverse = scaleParams.AutoReverse
				};
				animation2.SetDesiredFrameRate(24);
				scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, animation2);
			}
		}

		public static void SetMargin(UIElement element, MarginParamsExtension value)
		{
			element.SetValue(MarginProperty, value);
		}

		public static MarginParamsExtension GetMargin(UIElement element)
		{
			return (MarginParamsExtension)element.GetValue(MarginProperty);
		}

		private static void OnMarginParamsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			MarginParamsExtension transitionParams = e.NewValue as MarginParamsExtension;
			FrameworkElement target = d as FrameworkElement;
			if (transitionParams == null || target == null)
			{
				return;
			}
			target.Margin = transitionParams.From;
			RoutedEventHandler onLoaded = null;
			onLoaded = delegate
			{
				target.BeginInvoke(delegate
				{
					target.Loaded -= onLoaded;
					ThicknessAnimation thicknessAnimation = new ThicknessAnimation
					{
						From = transitionParams.From,
						To = transitionParams.To,
						FillBehavior = transitionParams.FillBehavior,
						BeginTime = TimeSpan.FromMilliseconds(transitionParams.BeginTime),
						Duration = new Duration(TimeSpan.FromMilliseconds(transitionParams.Duration)),
						EasingFunction = transitionParams.Ease
					};
					if (transitionParams.RepeatBehavior == RepeatBehavior.Forever || transitionParams.RepeatBehavior.HasDuration || (transitionParams.RepeatBehavior.HasDuration && transitionParams.RepeatBehavior.Count > 0.0))
					{
						thicknessAnimation.RepeatBehavior = transitionParams.RepeatBehavior;
					}
					Storyboard storyboard = new Storyboard
					{
						Children = { (Timeline)thicknessAnimation }
					};
					Storyboard.SetTarget(thicknessAnimation, target);
					Storyboard.SetTargetProperty(thicknessAnimation, new PropertyPath(FrameworkElement.MarginProperty));
					storyboard.Begin();
				}, DispatchPriority.DataBind);
			};
			if (target.IsLoaded())
			{
				onLoaded(null, null);
			}
			else
			{
				target.Loaded += onLoaded;
			}
		}

		public static void SetOpacity(UIElement element, IOpacityParams value)
		{
			element.SetValue(OpacityProperty, value);
		}

		public static IOpacityParams GetOpacity(UIElement element)
		{
			return (IOpacityParams)element.GetValue(OpacityProperty);
		}

		private static void OnOpacityChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			IOpacityParams opacityParams = e.OldValue as IOpacityParams;
			IOpacityParams opacityParams2 = e.NewValue as IOpacityParams;
			FrameworkElement frameworkElement = d as FrameworkElement;
			if (frameworkElement == null)
			{
				return;
			}
			if (opacityParams != null)
			{
				frameworkElement.Loaded -= OnLoadedForOpacity;
				frameworkElement.DataContextChanged -= OnDataContextChangedForOpacity;
				RemoveVisibilityChangedHandler(frameworkElement, OnVisibilityChangedForOpacity);
			}
			if (opacityParams2 == null)
			{
				return;
			}
			if (HasFlag(opacityParams2.TransitionOn, TransitionOn.Loaded) || HasFlag(opacityParams2.TransitionOn, TransitionOn.Once))
			{
				frameworkElement.Loaded += OnLoadedForOpacity;
				if (frameworkElement.IsLoaded())
				{
					OnLoadedForOpacity(frameworkElement, null);
				}
			}
			if (HasFlag(opacityParams2.TransitionOn, TransitionOn.DataContextChanged))
			{
				frameworkElement.DataContextChanged += OnDataContextChangedForOpacity;
			}
			if (HasFlag(opacityParams2.TransitionOn, TransitionOn.Visibility))
			{
				AddVisibilityChangedHandler(frameworkElement, OnVisibilityChangedForOpacity);
			}
		}

		private static void OnVisibilityChangedForOpacity(object sender, EventArgs e)
		{
			FrameworkElement frameworkElement = (FrameworkElement)((PropertyChangeNotifier)sender).PropertySource;
			Visibility visibility = GetVisibility(frameworkElement);
			if (visibility == Visibility.Visible)
			{
				frameworkElement.Visibility = Visibility.Visible;
			}
			DoOpacityTransition(GetOpacity(frameworkElement), frameworkElement, null, visibility);
		}

		private static void OnDataContextChangedForOpacity(object sender, DependencyPropertyChangedEventArgs e)
		{
			FrameworkElement frameworkElement = (FrameworkElement)sender;
			DoOpacityTransition(GetOpacity(frameworkElement), frameworkElement, null, null);
		}

		private static void OnLoadedForOpacity(object sender, RoutedEventArgs routedEventArgs)
		{
			FrameworkElement frameworkElement = (FrameworkElement)sender;
			DoOpacityTransition(GetOpacity(frameworkElement), frameworkElement, OnLoadedForOpacity, null);
		}

		private static void DoOpacityTransition(IOpacityParams transitionParams, FrameworkElement target, RoutedEventHandler onLoaded, Visibility? visibility)
		{
			bool reverse = IsVisibilityHidden(visibility);
			target.Opacity = (reverse ? transitionParams.To : transitionParams.From);
			if (onLoaded != null && HasFlag(transitionParams.TransitionOn, TransitionOn.Once))
			{
				target.Loaded -= onLoaded;
			}
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				From = (reverse ? transitionParams.To : transitionParams.From),
				To = (reverse ? transitionParams.From : transitionParams.To),
				FillBehavior = transitionParams.FillBehavior,
				BeginTime = TimeSpan.FromMilliseconds(transitionParams.BeginTime),
				Duration = new Duration(TimeSpan.FromMilliseconds(transitionParams.Duration)),
				EasingFunction = (reverse ? (transitionParams.ReverseEase ?? transitionParams.Ease) : transitionParams.Ease),
				AutoReverse = transitionParams.AutoReverse
			};
			if (transitionParams.RepeatBehavior == RepeatBehavior.Forever || transitionParams.RepeatBehavior.HasDuration || (transitionParams.RepeatBehavior.HasDuration && transitionParams.RepeatBehavior.Count > 0.0))
			{
				doubleAnimation.RepeatBehavior = transitionParams.RepeatBehavior;
			}
			doubleAnimation.SetDesiredFrameRate(24);
			Storyboard storyboard = new Storyboard();
			storyboard.Children.Add(doubleAnimation);
			Storyboard.SetTarget(doubleAnimation, target);
			Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(UIElement.OpacityProperty));
			doubleAnimation.Completed += delegate
			{
				if (visibility.HasValue)
				{
					target.Visibility = visibility.Value;
				}
				target.Opacity = (reverse ? transitionParams.From : transitionParams.To);
				storyboard.Stop();
			};
			storyboard.Begin();
		}

		public static void SetTranslate(UIElement element, ITranslateParams value)
		{
			element.SetValue(TranslateProperty, value);
		}

		public static ITranslateParams GetTranslate(UIElement element)
		{
			return (ITranslateParams)element.GetValue(TranslateProperty);
		}

		private static void OnTranslateParamsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ITranslateParams translateParams = e.OldValue as ITranslateParams;
			ITranslateParams translateParams2 = e.NewValue as ITranslateParams;
			FrameworkElement frameworkElement = d as FrameworkElement;
			if (frameworkElement == null)
			{
				return;
			}
			if (translateParams != null)
			{
				frameworkElement.Loaded -= OnLoadedForTranslate;
				frameworkElement.DataContextChanged -= OnDataContextChangedForTranslate;
				RemoveVisibilityChangedHandler(frameworkElement, OnVisibilityChangedForTranslate);
			}
			if (translateParams2 == null)
			{
				return;
			}
			if (HasFlag(translateParams2.TransitionOn, TransitionOn.Loaded) || HasFlag(translateParams2.TransitionOn, TransitionOn.Once))
			{
				frameworkElement.Loaded += OnLoadedForTranslate;
				if (frameworkElement.IsLoaded())
				{
					OnLoadedForTranslate(frameworkElement, null);
				}
			}
			if (HasFlag(translateParams2.TransitionOn, TransitionOn.DataContextChanged))
			{
				frameworkElement.DataContextChanged += OnDataContextChangedForTranslate;
			}
			if (HasFlag(translateParams2.TransitionOn, TransitionOn.Visibility))
			{
				AddVisibilityChangedHandler(frameworkElement, OnVisibilityChangedForTranslate);
			}
		}

		private static void OnVisibilityChangedForTranslate(object sender, EventArgs e)
		{
			FrameworkElement frameworkElement = (FrameworkElement)((PropertyChangeNotifier)sender).PropertySource;
			Visibility visibility = GetVisibility(frameworkElement);
			if (visibility == Visibility.Visible)
			{
				frameworkElement.Visibility = Visibility.Visible;
			}
			DoTranslateTransition(GetTranslate(frameworkElement), frameworkElement, null, visibility);
		}

		private static void OnDataContextChangedForTranslate(object sender, DependencyPropertyChangedEventArgs e)
		{
			FrameworkElement frameworkElement = (FrameworkElement)sender;
			DoTranslateTransition(GetTranslate(frameworkElement), frameworkElement, null, null);
		}

		private static void OnLoadedForTranslate(object sender, RoutedEventArgs e)
		{
			FrameworkElement frameworkElement = (FrameworkElement)sender;
			DoTranslateTransition(GetTranslate(frameworkElement), frameworkElement, OnLoadedForTranslate, null);
		}

		private static void DoTranslateTransition(ITranslateParams transitionParams, FrameworkElement target, RoutedEventHandler onLoaded, Visibility? visibility)
		{
			if (onLoaded != null && HasFlag(transitionParams.TransitionOn, TransitionOn.Once))
			{
				target.Loaded -= onLoaded;
			}
			bool flag = IsVisibilityHidden(visibility);
			TranslateTransform renderTransform = new TranslateTransform
			{
				X = (flag ? transitionParams.To.X : transitionParams.From.X),
				Y = (flag ? transitionParams.To.Y : transitionParams.From.Y)
			};
			target.RenderTransform = renderTransform;
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				From = (flag ? transitionParams.To.X : transitionParams.From.X),
				To = (flag ? transitionParams.From.X : transitionParams.To.X),
				FillBehavior = transitionParams.FillBehavior,
				BeginTime = TimeSpan.FromMilliseconds(transitionParams.BeginTime),
				Duration = new Duration(TimeSpan.FromMilliseconds(transitionParams.Duration)),
				EasingFunction = (flag ? (transitionParams.ReverseEase ?? transitionParams.Ease) : transitionParams.Ease),
				AutoReverse = transitionParams.AutoReverse
			};
			DoubleAnimation doubleAnimation2 = new DoubleAnimation
			{
				From = (flag ? transitionParams.To.Y : transitionParams.From.Y),
				To = (flag ? transitionParams.From.Y : transitionParams.To.Y),
				FillBehavior = transitionParams.FillBehavior,
				BeginTime = TimeSpan.FromMilliseconds(transitionParams.BeginTime),
				Duration = new Duration(TimeSpan.FromMilliseconds(transitionParams.Duration)),
				EasingFunction = (flag ? (transitionParams.ReverseEase ?? transitionParams.Ease) : transitionParams.Ease),
				AutoReverse = transitionParams.AutoReverse
			};
			if (transitionParams.RepeatBehavior == RepeatBehavior.Forever || transitionParams.RepeatBehavior.HasDuration || (transitionParams.RepeatBehavior.HasDuration && transitionParams.RepeatBehavior.Count > 0.0))
			{
				doubleAnimation.RepeatBehavior = transitionParams.RepeatBehavior;
				doubleAnimation2.RepeatBehavior = transitionParams.RepeatBehavior;
			}
			if (visibility.HasValue)
			{
				doubleAnimation.Completed += delegate
				{
					target.Visibility = visibility.Value;
				};
			}
			doubleAnimation.SetDesiredFrameRate(24);
			doubleAnimation2.SetDesiredFrameRate(24);
			target.RenderTransform.BeginAnimation(TranslateTransform.XProperty, doubleAnimation);
			target.RenderTransform.BeginAnimation(TranslateTransform.YProperty, doubleAnimation2);
		}

		public static void SetVisibility(UIElement element, Visibility value)
		{
			element.SetValue(VisibilityProperty, value);
		}

		public static Visibility GetVisibility(UIElement element)
		{
			return (Visibility)element.GetValue(VisibilityProperty);
		}

		private static bool HasFlag(TransitionOn transitionOn, TransitionOn flag)
		{
			return (transitionOn & flag) != 0;
		}

		public static void AddVisibilityChangedHandler(DependencyObject d, EventHandler handler)
		{
			PropertyChangeNotifier propertyChangeNotifier = new PropertyChangeNotifier(d, VisibilityProperty);
			propertyChangeNotifier.ValueChanged += handler;
			if ((Visibility)d.GetValue(VisibilityProperty) == Visibility.Visible)
			{
				handler(propertyChangeNotifier, EventArgs.Empty);
			}
		}

		public static void RemoveVisibilityChangedHandler(DependencyObject d, EventHandler handler)
		{
			if (d == null)
			{
				throw new ArgumentNullException("d");
			}
			List<PropertyChangeNotifier> notifiers = PropertyChangeNotifier.GetNotifiers(d);
			PropertyChangeNotifier propertyChangeNotifier = ((notifiers != null) ? notifiers.FirstOrDefault((PropertyChangeNotifier n) => n.PropertySource == d) : null);
			if (propertyChangeNotifier != null)
			{
				propertyChangeNotifier.ValueChanged -= handler;
				propertyChangeNotifier.Dispose();
				notifiers.Remove(propertyChangeNotifier);
			}
		}

		private static bool IsVisibilityHidden(Visibility? visibility)
		{
			return visibility == Visibility.Collapsed || visibility == Visibility.Hidden;
		}
	}
}
