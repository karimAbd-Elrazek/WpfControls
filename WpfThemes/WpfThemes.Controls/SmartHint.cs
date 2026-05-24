using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace WpfThemes.Controls
{
	[TemplateVisualState(GroupName = "ContentStates", Name = "ContentEmpty")]
	[TemplateVisualState(GroupName = "ContentStates", Name = "ContentNotEmpty")]
	[TemplateVisualState(GroupName = "ContentStates", Name = "HintRestingPosition")]
	[TemplateVisualState(GroupName = "ContentStates", Name = "HintFloatingPosition")]
	public class SmartHint : Control
	{
		public const string ContentStatesGroupName = "ContentStates";

		[Obsolete]
		public const string ContentEmptyName = "ContentEmpty";

		[Obsolete]
		public const string ContentNotEmptyName = "ContentNotEmpty";

		public const string HintRestingPositionName = "HintRestingPosition";

		public const string HintFloatingPositionName = "HintFloatingPosition";

		public static readonly DependencyProperty HintProxyProperty;

		public static readonly DependencyProperty HintProperty;

		private static readonly DependencyPropertyKey IsContentNullOrEmptyPropertyKey;

		public static readonly DependencyProperty IsContentNullOrEmptyProperty;

		private static readonly DependencyPropertyKey IsHintInFloatingPositionPropertyKey;

		public static readonly DependencyProperty IsHintInFloatingPositionProperty;

		public static readonly DependencyProperty UseFloatingProperty;

		public static readonly DependencyProperty FloatingScaleProperty;

		public static readonly DependencyProperty FloatingOffsetProperty;

		public static readonly DependencyProperty HintOpacityProperty;

		public IHintProxy HintProxy
		{
			get
			{
				return (IHintProxy)GetValue(HintProxyProperty);
			}
			set
			{
				SetValue(HintProxyProperty, value);
			}
		}

		public object Hint
		{
			get
			{
				return GetValue(HintProperty);
			}
			set
			{
				SetValue(HintProperty, value);
			}
		}

		public bool IsContentNullOrEmpty
		{
			get
			{
				return (bool)GetValue(IsContentNullOrEmptyProperty);
			}
			private set
			{
				SetValue(IsContentNullOrEmptyPropertyKey, value);
			}
		}

		public bool IsHintInFloatingPosition
		{
			get
			{
				return (bool)GetValue(IsHintInFloatingPositionProperty);
			}
			private set
			{
				SetValue(IsHintInFloatingPositionPropertyKey, value);
			}
		}

		public bool UseFloating
		{
			get
			{
				return (bool)GetValue(UseFloatingProperty);
			}
			set
			{
				SetValue(UseFloatingProperty, value);
			}
		}

		public double FloatingScale
		{
			get
			{
				return (double)GetValue(FloatingScaleProperty);
			}
			set
			{
				SetValue(FloatingScaleProperty, value);
			}
		}

		public Point FloatingOffset
		{
			get
			{
				return (Point)GetValue(FloatingOffsetProperty);
			}
			set
			{
				SetValue(FloatingOffsetProperty, value);
			}
		}

		public double HintOpacity
		{
			get
			{
				return (double)GetValue(HintOpacityProperty);
			}
			set
			{
				SetValue(HintOpacityProperty, value);
			}
		}

		static SmartHint()
		{
			HintProxyProperty = DependencyProperty.Register("HintProxy", typeof(IHintProxy), typeof(SmartHint), new PropertyMetadata(null, HintProxyPropertyChangedCallback));
			HintProperty = DependencyProperty.Register("Hint", typeof(object), typeof(SmartHint), new PropertyMetadata(null));
			IsContentNullOrEmptyPropertyKey = DependencyProperty.RegisterReadOnly("IsContentNullOrEmpty", typeof(bool), typeof(SmartHint), new PropertyMetadata(false));
			IsContentNullOrEmptyProperty = IsContentNullOrEmptyPropertyKey.DependencyProperty;
			IsHintInFloatingPositionPropertyKey = DependencyProperty.RegisterReadOnly("IsHintInFloatingPosition", typeof(bool), typeof(SmartHint), new PropertyMetadata(false));
			IsHintInFloatingPositionProperty = IsHintInFloatingPositionPropertyKey.DependencyProperty;
			UseFloatingProperty = DependencyProperty.Register("UseFloating", typeof(bool), typeof(SmartHint), new PropertyMetadata(false));
			FloatingScaleProperty = DependencyProperty.Register("FloatingScale", typeof(double), typeof(SmartHint), new PropertyMetadata(0.74));
			FloatingOffsetProperty = DependencyProperty.Register("FloatingOffset", typeof(Point), typeof(SmartHint), new PropertyMetadata(new Point(1.0, -16.0)));
			HintOpacityProperty = DependencyProperty.Register("HintOpacity", typeof(double), typeof(SmartHint), new PropertyMetadata(0.46));
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SmartHint), new FrameworkPropertyMetadata(typeof(SmartHint)));
		}

		public SmartHint()
		{
			base.IsHitTestVisible = false;
			base.HorizontalAlignment = HorizontalAlignment.Left;
			base.VerticalAlignment = VerticalAlignment.Top;
		}

		private static void HintProxyPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
		{
			SmartHint smartHint = dependencyObject as SmartHint;
			if (smartHint != null)
			{
				IHintProxy hintProxy = dependencyPropertyChangedEventArgs.OldValue as IHintProxy;
				if (hintProxy != null)
				{
					hintProxy.IsVisibleChanged -= smartHint.OnHintProxyIsVisibleChanged;
					hintProxy.ContentChanged -= smartHint.OnHintProxyContentChanged;
					hintProxy.Loaded -= smartHint.OnHintProxyContentChanged;
					hintProxy.FocusedChanged -= smartHint.OnHintProxyFocusedChanged;
					hintProxy.Dispose();
				}
				hintProxy = dependencyPropertyChangedEventArgs.NewValue as IHintProxy;
				if (hintProxy != null)
				{
					hintProxy.IsVisibleChanged += smartHint.OnHintProxyIsVisibleChanged;
					hintProxy.ContentChanged += smartHint.OnHintProxyContentChanged;
					hintProxy.Loaded += smartHint.OnHintProxyContentChanged;
					hintProxy.FocusedChanged += smartHint.OnHintProxyFocusedChanged;
					smartHint.RefreshState(false);
				}
			}
		}

		protected virtual void OnHintProxyFocusedChanged(object sender, EventArgs e)
		{
			if (HintProxy.IsLoaded)
			{
				RefreshState(true);
			}
			else
			{
				HintProxy.Loaded += HintProxySetStateOnLoaded;
			}
		}

		protected virtual void OnHintProxyContentChanged(object sender, EventArgs e)
		{
			IsContentNullOrEmpty = HintProxy.IsEmpty();
			if (HintProxy.IsLoaded)
			{
				RefreshState(true);
			}
			else
			{
				HintProxy.Loaded += HintProxySetStateOnLoaded;
			}
		}

		private void HintProxySetStateOnLoaded(object sender, EventArgs e)
		{
			RefreshState(false);
			HintProxy.Loaded -= HintProxySetStateOnLoaded;
		}

		protected virtual void OnHintProxyIsVisibleChanged(object sender, EventArgs e)
		{
			RefreshState(false);
		}

		private void RefreshState(bool useTransitions)
		{
			IHintProxy proxy = HintProxy;
			if (proxy != null && proxy.IsVisible)
			{
				Action action = delegate
				{
					string empty = string.Empty;
					bool flag = proxy.IsEmpty();
					bool flag2 = proxy.IsFocused();
					empty = ((!UseFloating) ? ((!flag) ? "HintFloatingPosition" : "HintRestingPosition") : ((!flag || flag2) ? "HintFloatingPosition" : "HintRestingPosition"));
					IsHintInFloatingPosition = empty == "HintFloatingPosition";
					VisualStateManager.GoToState(this, empty, useTransitions);
				};
				if (DesignerProperties.GetIsInDesignMode(this))
				{
					action();
				}
				else
				{
					base.Dispatcher.BeginInvoke(action);
				}
			}
		}
	}
}
