using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace WpfThemes.Transitions
{
	[TemplatePart(Name = "PART_Background", Type = typeof(Rectangle))]
	public class BlinkControl : ContentControl
	{
		public static readonly DependencyProperty FromOpacityProperty = DependencyProperty.Register("FromOpacity", typeof(double), typeof(BlinkControl), new PropertyMetadata(0.0, OnAnyPropertyChanged));

		public static readonly DependencyProperty ToOpacityProperty = DependencyProperty.Register("ToOpacity", typeof(double), typeof(BlinkControl), new PropertyMetadata(0.0, OnAnyPropertyChanged));

		public static readonly DependencyProperty DurationProperty = DependencyProperty.Register("Duration", typeof(double), typeof(BlinkControl), new PropertyMetadata(0.0, OnAnyPropertyChanged));

		public static readonly DependencyProperty EasingProperty = DependencyProperty.Register("Easing", typeof(EasingFunctionBase), typeof(BlinkControl), new PropertyMetadata(null, OnAnyPropertyChanged));

		public static readonly DependencyProperty RadiusXProperty = DependencyProperty.Register("RadiusX", typeof(double), typeof(BlinkControl), new PropertyMetadata(0.0));

		public static readonly DependencyProperty RadiusYProperty = DependencyProperty.Register("RadiusY", typeof(double), typeof(BlinkControl), new PropertyMetadata(0.0));

		private Rectangle backgroundElement;

		public double ToOpacity
		{
			get
			{
				return (double)GetValue(ToOpacityProperty);
			}
			set
			{
				SetValue(ToOpacityProperty, value);
			}
		}

		public double FromOpacity
		{
			get
			{
				return (double)GetValue(FromOpacityProperty);
			}
			set
			{
				SetValue(FromOpacityProperty, value);
			}
		}

		public double Duration
		{
			get
			{
				return (double)GetValue(DurationProperty);
			}
			set
			{
				SetValue(DurationProperty, value);
			}
		}

		public EasingFunctionBase Easing
		{
			get
			{
				return (EasingFunctionBase)GetValue(EasingProperty);
			}
			set
			{
				SetValue(EasingProperty, value);
			}
		}

		public double RadiusX
		{
			get
			{
				return (double)GetValue(RadiusXProperty);
			}
			set
			{
				SetValue(RadiusXProperty, value);
			}
		}

		public double RadiusY
		{
			get
			{
				return (double)GetValue(RadiusYProperty);
			}
			set
			{
				SetValue(RadiusYProperty, value);
			}
		}

		public BlinkControl()
		{
			base.DefaultStyleKey = typeof(BlinkControl);
		}

		public override void OnApplyTemplate()
		{
			base.OnApplyTemplate();
			backgroundElement = (Rectangle)GetTemplateChild("PART_Background");
			UpdateTransition();
		}

		private static void OnAnyPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((BlinkControl)d).UpdateTransition();
		}

		private void UpdateTransition()
		{
			if (backgroundElement != null)
			{
				Transitions.SetOpacity(backgroundElement, new OpacityParams
				{
					BeginTime = 0.0,
					Duration = Duration,
					Ease = Easing,
					From = FromOpacity,
					To = ToOpacity,
					TransitionOn = (TransitionOn.Once | TransitionOn.DataContextChanged)
				});
			}
		}
	}
}
