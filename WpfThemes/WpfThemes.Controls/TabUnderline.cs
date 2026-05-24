using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfThemes.Controls
{
	[TemplatePart(Name = "PART_UnderlineBorder", Type = typeof(Border))]
	public class TabUnderline : ContentControl
	{
		public const string UnderlineBorderPartName = "PART_UnderlineBorder";

		private Border _underlineBorder;

		public static readonly DependencyProperty PlacementProperty;

		public static readonly DependencyProperty LineThicknessProperty;

		public static readonly DependencyProperty LineExtentProperty;

		public Dock Placement
		{
			get
			{
				return (Dock)GetValue(PlacementProperty);
			}
			set
			{
				SetValue(PlacementProperty, value);
			}
		}

		public double LineThickness
		{
			get
			{
				return (double)GetValue(LineThicknessProperty);
			}
			set
			{
				SetValue(LineThicknessProperty, value);
			}
		}

		public double LineExtent
		{
			get
			{
				return (double)GetValue(LineExtentProperty);
			}
			set
			{
				SetValue(LineExtentProperty, value);
			}
		}

		static TabUnderline()
		{
			PlacementProperty = DependencyProperty.Register("Placement", typeof(Dock), typeof(TabUnderline), new PropertyMetadata(Dock.Left, delegate(DependencyObject o, DependencyPropertyChangedEventArgs _)
			{
				TabUnderline obj3 = o as TabUnderline;
				if (obj3 != null)
				{
					obj3.ApplyBorderProperties();
				}
			}));
			LineThicknessProperty = DependencyProperty.Register("LineThickness", typeof(double), typeof(TabUnderline), new PropertyMetadata(1.0, delegate(DependencyObject o, DependencyPropertyChangedEventArgs _)
			{
				TabUnderline obj2 = o as TabUnderline;
				if (obj2 != null)
				{
					obj2.ApplyBorderProperties();
				}
			}));
			LineExtentProperty = DependencyProperty.Register("LineExtent", typeof(double), typeof(TabUnderline), new PropertyMetadata(double.NaN, delegate(DependencyObject o, DependencyPropertyChangedEventArgs _)
			{
				TabUnderline obj = o as TabUnderline;
				if (obj != null)
				{
					obj.ApplyBorderProperties();
				}
			}));
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(TabUnderline), new FrameworkPropertyMetadata(typeof(TabUnderline)));
		}

		public override void OnApplyTemplate()
		{
			base.OnApplyTemplate();
			_underlineBorder = GetTemplateChild("PART_UnderlineBorder") as Border;
			ApplyBorderProperties();
		}

		private void ApplyBorderProperties()
		{
			if (_underlineBorder == null)
			{
				return;
			}
			Action invokeAction = delegate
			{
				_underlineBorder.Height = double.NaN;
				_underlineBorder.Width = double.NaN;
				_underlineBorder.BorderThickness = default(Thickness);
				switch (Placement)
				{
				case Dock.Left:
					_underlineBorder.Width = LineExtent;
					_underlineBorder.BorderThickness = new Thickness(LineThickness, 0.0, 0.0, 0.0);
					break;
				case Dock.Top:
					_underlineBorder.Height = LineExtent;
					_underlineBorder.BorderThickness = new Thickness(0.0, LineThickness, 0.0, 0.0);
					break;
				case Dock.Right:
					_underlineBorder.Width = LineExtent;
					_underlineBorder.BorderThickness = new Thickness(0.0, 0.0, LineThickness, 0.0);
					break;
				case Dock.Bottom:
					_underlineBorder.Height = LineExtent;
					_underlineBorder.BorderThickness = new Thickness(0.0, 0.0, 0.0, LineThickness);
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
				InvalidateVisual();
			};
			this.ExecuteWhenLoaded(invokeAction);
		}
	}
}
