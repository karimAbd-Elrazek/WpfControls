using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;

namespace WpfThemes.Controls
{
	public static class ShadowAssist
	{
		public static readonly DependencyProperty ShadowDepthProperty = DependencyProperty.RegisterAttached("ShadowDepth", typeof(ShadowDepth), typeof(ShadowAssist), new FrameworkPropertyMetadata(ShadowDepth.Depth0, FrameworkPropertyMetadataOptions.AffectsRender));

		private static readonly DependencyPropertyKey LocalInfoPropertyKey = DependencyProperty.RegisterAttachedReadOnly("LocalInfo", typeof(ShadowLocalInfo), typeof(ShadowAssist), new PropertyMetadata((object)null));

		public static readonly DependencyProperty DarkenProperty = DependencyProperty.RegisterAttached("Darken", typeof(bool), typeof(ShadowAssist), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender, DarkenPropertyChangedCallback));

		public static readonly DependencyProperty CacheModeProperty = DependencyProperty.RegisterAttached("CacheMode", typeof(CacheMode), typeof(ShadowAssist), new FrameworkPropertyMetadata(new BitmapCache
		{
			EnableClearType = true,
			SnapsToDevicePixels = true
		}, FrameworkPropertyMetadataOptions.Inherits));

		public static readonly DependencyProperty ShadowEdgesProperty = DependencyProperty.RegisterAttached("ShadowEdges", typeof(ShadowEdges), typeof(ShadowAssist), new PropertyMetadata(ShadowEdges.All));

		public static void SetShadowDepth(DependencyObject element, ShadowDepth value)
		{
			element.SetValue(ShadowDepthProperty, value);
		}

		public static ShadowDepth GetShadowDepth(DependencyObject element)
		{
			return (ShadowDepth)element.GetValue(ShadowDepthProperty);
		}

		private static void SetLocalInfo(DependencyObject element, ShadowLocalInfo value)
		{
			element.SetValue(LocalInfoPropertyKey, value);
		}

		private static ShadowLocalInfo GetLocalInfo(DependencyObject element)
		{
			return (ShadowLocalInfo)element.GetValue(LocalInfoPropertyKey.DependencyProperty);
		}

		private static void DarkenPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
		{
			UIElement uIElement = dependencyObject as UIElement;
			DropShadowEffect dropShadowEffect = ((uIElement != null) ? uIElement.Effect : null) as DropShadowEffect;
			if (dropShadowEffect == null)
			{
				return;
			}
			if ((bool)dependencyPropertyChangedEventArgs.NewValue)
			{
				SetLocalInfo(dependencyObject, new ShadowLocalInfo(dropShadowEffect.Opacity));
				DoubleAnimation animation = new DoubleAnimation(1.0, new Duration(TimeSpan.FromMilliseconds(350.0)))
				{
					FillBehavior = FillBehavior.HoldEnd
				};
				dropShadowEffect.BeginAnimation(DropShadowEffect.OpacityProperty, animation);
				return;
			}
			ShadowLocalInfo localInfo = GetLocalInfo(dependencyObject);
			if (localInfo != null)
			{
				DoubleAnimation animation2 = new DoubleAnimation(localInfo.StandardOpacity, new Duration(TimeSpan.FromMilliseconds(350.0)))
				{
					FillBehavior = FillBehavior.HoldEnd
				};
				dropShadowEffect.BeginAnimation(DropShadowEffect.OpacityProperty, animation2);
			}
		}

		public static void SetDarken(DependencyObject element, bool value)
		{
			element.SetValue(DarkenProperty, value);
		}

		public static bool GetDarken(DependencyObject element)
		{
			return (bool)element.GetValue(DarkenProperty);
		}

		public static void SetCacheMode(DependencyObject element, CacheMode value)
		{
			element.SetValue(CacheModeProperty, value);
		}

		public static CacheMode GetCacheMode(DependencyObject element)
		{
			return (CacheMode)element.GetValue(CacheModeProperty);
		}

		public static void SetShadowEdges(DependencyObject element, ShadowEdges value)
		{
			element.SetValue(ShadowEdgesProperty, value);
		}

		public static ShadowEdges GetShadowEdges(DependencyObject element)
		{
			return (ShadowEdges)element.GetValue(ShadowEdgesProperty);
		}
	}
}
