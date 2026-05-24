using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfThemes.Transitions
{
	[TemplatePart(Name = "PART_PaintArea", Type = typeof(Shape))]
	[TemplatePart(Name = "PART_MainContent", Type = typeof(ContentPresenter))]
	public class AnimatedContentControl : ContentControl
	{
		private Shape _mPaintArea;

		private ContentPresenter _mMainContent;

		static AnimatedContentControl()
		{
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(AnimatedContentControl), new FrameworkPropertyMetadata(typeof(AnimatedContentControl)));
		}

		public override void OnApplyTemplate()
		{
			_mPaintArea = GetTemplateChild("PART_PaintArea") as Shape;
			_mMainContent = GetTemplateChild("PART_MainContent") as ContentPresenter;
			base.OnApplyTemplate();
		}

		protected override void OnContentChanged(object oldContent, object newContent)
		{
			if (_mPaintArea != null && _mMainContent != null)
			{
				_mPaintArea.Fill = CreateBrushFromVisual(_mMainContent);
				BeginAnimateContentReplacement();
			}
			base.OnContentChanged(oldContent, newContent);
		}

		private void BeginAnimateContentReplacement()
		{
			TranslateTransform translateTransform = new TranslateTransform();
			TranslateTransform translateTransform2 = new TranslateTransform();
			_mPaintArea.RenderTransform = translateTransform2;
			_mMainContent.RenderTransform = translateTransform;
			_mPaintArea.Visibility = Visibility.Visible;
			translateTransform.BeginAnimation(TranslateTransform.XProperty, CreateAnimation(base.ActualWidth, 0.0));
			translateTransform2.BeginAnimation(TranslateTransform.XProperty, CreateAnimation(0.0, 0.0 - base.ActualWidth, delegate
			{
				_mPaintArea.Visibility = Visibility.Hidden;
			}));
		}

		private AnimationTimeline CreateAnimation(double from, double to, EventHandler whenDone = null)
		{
			IEasingFunction easingFunction = new BackEase
			{
				Amplitude = 0.5,
				EasingMode = EasingMode.EaseOut
			};
			Duration duration = new Duration(TimeSpan.FromSeconds(0.5));
			DoubleAnimation doubleAnimation = new DoubleAnimation(from, to, duration)
			{
				EasingFunction = easingFunction
			};
			if (whenDone != null)
			{
				doubleAnimation.Completed += whenDone;
			}
			doubleAnimation.Freeze();
			return doubleAnimation;
		}

		private Brush CreateBrushFromVisual(Visual v)
		{
			if (v == null)
			{
				throw new ArgumentNullException("v");
			}
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)base.ActualWidth, (int)base.ActualHeight, 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(v);
			ImageBrush imageBrush = new ImageBrush(renderTargetBitmap);
			imageBrush.Freeze();
			return imageBrush;
		}
	}
}
