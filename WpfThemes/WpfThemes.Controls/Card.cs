using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfThemes.Controls
{
	[TemplatePart(Name = "PART_ClipBorder", Type = typeof(Border))]
	public class Card : ContentControl
	{
		public const string ClipBorderPartName = "PART_ClipBorder";

		private Border _clipBorder;

		public static readonly DependencyProperty UniformCornerRadiusProperty;

		private static readonly DependencyPropertyKey ContentClipPropertyKey;

		public static readonly DependencyProperty ContentClipProperty;

		public double UniformCornerRadius
		{
			get
			{
				return (double)GetValue(UniformCornerRadiusProperty);
			}
			set
			{
				SetValue(UniformCornerRadiusProperty, value);
			}
		}

		public Geometry ContentClip
		{
			get
			{
				return (Geometry)GetValue(ContentClipProperty);
			}
			private set
			{
				SetValue(ContentClipPropertyKey, value);
			}
		}

		static Card()
		{
			UniformCornerRadiusProperty = DependencyProperty.Register("UniformCornerRadius", typeof(double), typeof(Card), new FrameworkPropertyMetadata(2.0, FrameworkPropertyMetadataOptions.AffectsRender));
			ContentClipPropertyKey = DependencyProperty.RegisterReadOnly("ContentClip", typeof(Geometry), typeof(Card), new PropertyMetadata((object)null));
			ContentClipProperty = ContentClipPropertyKey.DependencyProperty;
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(Card), new FrameworkPropertyMetadata(typeof(Card)));
		}

		public override void OnApplyTemplate()
		{
			base.OnApplyTemplate();
			_clipBorder = base.Template.FindName("PART_ClipBorder", this) as Border;
		}

		protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
		{
			base.OnRenderSizeChanged(sizeInfo);
			if (_clipBorder != null)
			{
				Point point = new Point(Math.Max(0.0, _clipBorder.ActualWidth), Math.Max(0.0, _clipBorder.ActualHeight));
				Rect rect = new Rect(default(Point), new Point(point.X, point.Y));
				ContentClip = new RectangleGeometry(rect, UniformCornerRadius, UniformCornerRadius);
			}
		}
	}
}
