using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using ControlzEx;

namespace WpfThemes.Controls
{
	[TemplatePart(Name = "PART_Popup", Type = typeof(Popup))]
	[TemplatePart(Name = "PART_PopupContentControl", Type = typeof(ContentControl))]
	[TemplatePart(Name = "PART_Toggle", Type = typeof(ToggleButton))]
	[TemplateVisualState(GroupName = "PopupStates", Name = "IsOpen")]
	[TemplateVisualState(GroupName = "PopupStates", Name = "IsClosed")]
	[ContentProperty("PopupContent")]
	public class PopupBox : ContentControl
	{
		public const string PopupPartName = "PART_Popup";

		public const string TogglePartName = "PART_Toggle";

		public const string PopupContentControlPartName = "PART_PopupContentControl";

		public const string PopupIsOpenStateName = "IsOpen";

		public const string PopupIsClosedStateName = "IsClosed";

		private PopupEx _popup;

		private ContentControl _popupContentControl;

		private ToggleButton _toggleButton;

		private Point _popupPointFromLastRequest;

		private Point _lastRelativePositon;

		public static readonly DependencyProperty ToggleContentProperty;

		public static readonly DependencyProperty ToggleContentTemplateProperty;

		public static readonly DependencyProperty ToggleCheckedContentProperty;

		public static readonly DependencyProperty ToggleCheckedContentTemplateProperty;

		public static readonly DependencyProperty ToggleCheckedContentCommandProperty;

		public static readonly DependencyProperty ToggleCheckedContentCommandParameterProperty;

		public static readonly DependencyProperty PopupContentProperty;

		public static readonly DependencyProperty PopupContentTemplateProperty;

		public static readonly DependencyProperty IsPopupOpenProperty;

		public static readonly DependencyProperty StaysOpenProperty;

		public static readonly DependencyProperty PlacementModeProperty;

		public static readonly DependencyProperty PopupModeProperty;

		public static readonly DependencyProperty UnfurlOrientationProperty;

		public static readonly RoutedEvent ToggleCheckedContentClickEvent;

		public static readonly RoutedEvent OpenedEvent;

		public static readonly RoutedEvent ClosedEvent;

		public object ToggleContent
		{
			get
			{
				return GetValue(ToggleContentProperty);
			}
			set
			{
				SetValue(ToggleContentProperty, value);
			}
		}

		public DataTemplate ToggleContentTemplate
		{
			get
			{
				return (DataTemplate)GetValue(ToggleContentTemplateProperty);
			}
			set
			{
				SetValue(ToggleContentTemplateProperty, value);
			}
		}

		public object ToggleCheckedContent
		{
			get
			{
				return GetValue(ToggleCheckedContentProperty);
			}
			set
			{
				SetValue(ToggleCheckedContentProperty, value);
			}
		}

		public DataTemplate ToggleCheckedContentTemplate
		{
			get
			{
				return (DataTemplate)GetValue(ToggleCheckedContentTemplateProperty);
			}
			set
			{
				SetValue(ToggleCheckedContentTemplateProperty, value);
			}
		}

		public ICommand ToggleCheckedContentCommand
		{
			get
			{
				return (ICommand)GetValue(ToggleCheckedContentCommandProperty);
			}
			set
			{
				SetValue(ToggleCheckedContentCommandProperty, value);
			}
		}

		public object ToggleCheckedContentCommandParameter
		{
			get
			{
				return GetValue(ToggleCheckedContentCommandParameterProperty);
			}
			set
			{
				SetValue(ToggleCheckedContentCommandParameterProperty, value);
			}
		}

		public object PopupContent
		{
			get
			{
				return GetValue(PopupContentProperty);
			}
			set
			{
				SetValue(PopupContentProperty, value);
			}
		}

		public DataTemplate PopupContentTemplate
		{
			get
			{
				return (DataTemplate)GetValue(PopupContentTemplateProperty);
			}
			set
			{
				SetValue(PopupContentTemplateProperty, value);
			}
		}

		public bool IsPopupOpen
		{
			get
			{
				return (bool)GetValue(IsPopupOpenProperty);
			}
			set
			{
				SetValue(IsPopupOpenProperty, value);
			}
		}

		public bool StaysOpen
		{
			get
			{
				return (bool)GetValue(StaysOpenProperty);
			}
			set
			{
				SetValue(StaysOpenProperty, value);
			}
		}

		public PopupBoxPlacementMode PlacementMode
		{
			get
			{
				return (PopupBoxPlacementMode)GetValue(PlacementModeProperty);
			}
			set
			{
				SetValue(PlacementModeProperty, value);
			}
		}

		public PopupBoxPopupMode PopupMode
		{
			get
			{
				return (PopupBoxPopupMode)GetValue(PopupModeProperty);
			}
			set
			{
				SetValue(PopupModeProperty, value);
			}
		}

		public Orientation UnfurlOrientation
		{
			get
			{
				return (Orientation)GetValue(UnfurlOrientationProperty);
			}
			set
			{
				SetValue(UnfurlOrientationProperty, value);
			}
		}

		public CustomPopupPlacementCallback PopupPlacementMethod
		{
			get
			{
				return GetPopupPlacement;
			}
		}

		[Category("Behavior")]
		public event RoutedEventHandler ToggleCheckedContentClick
		{
			add
			{
				AddHandler(ToggleCheckedContentClickEvent, value);
			}
			remove
			{
				RemoveHandler(ToggleCheckedContentClickEvent, value);
			}
		}

		public event RoutedEventHandler Opened
		{
			add
			{
				AddHandler(OpenedEvent, value);
			}
			remove
			{
				RemoveHandler(OpenedEvent, value);
			}
		}

		public event RoutedEventHandler Closed
		{
			add
			{
				AddHandler(ClosedEvent, value);
			}
			remove
			{
				RemoveHandler(ClosedEvent, value);
			}
		}

		static PopupBox()
		{
			ToggleContentProperty = DependencyProperty.Register("ToggleContent", typeof(object), typeof(PopupBox), new PropertyMetadata((object)null));
			ToggleContentTemplateProperty = DependencyProperty.Register("ToggleContentTemplate", typeof(DataTemplate), typeof(PopupBox), new PropertyMetadata((object)null));
			ToggleCheckedContentProperty = DependencyProperty.Register("ToggleCheckedContent", typeof(object), typeof(PopupBox), new PropertyMetadata((object)null));
			ToggleCheckedContentTemplateProperty = DependencyProperty.Register("ToggleCheckedContentTemplate", typeof(DataTemplate), typeof(PopupBox), new PropertyMetadata((object)null));
			ToggleCheckedContentCommandProperty = DependencyProperty.Register("ToggleCheckedContentCommand", typeof(ICommand), typeof(PopupBox), new PropertyMetadata((object)null));
			ToggleCheckedContentCommandParameterProperty = DependencyProperty.Register("ToggleCheckedContentCommandParameter", typeof(object), typeof(PopupBox), new PropertyMetadata((object)null));
			PopupContentProperty = DependencyProperty.Register("PopupContent", typeof(object), typeof(PopupBox), new PropertyMetadata((object)null));
			PopupContentTemplateProperty = DependencyProperty.Register("PopupContentTemplate", typeof(DataTemplate), typeof(PopupBox), new PropertyMetadata((object)null));
			IsPopupOpenProperty = DependencyProperty.Register("IsPopupOpen", typeof(bool), typeof(PopupBox), new FrameworkPropertyMetadata(false, IsPopupOpenPropertyChangedCallback));
			StaysOpenProperty = DependencyProperty.Register("StaysOpen", typeof(bool), typeof(PopupBox), new PropertyMetadata(false));
			PlacementModeProperty = DependencyProperty.Register("PlacementMode", typeof(PopupBoxPlacementMode), typeof(PopupBox), new PropertyMetadata(PopupBoxPlacementMode.BottomAndAlignLeftEdges, PlacementModePropertyChangedCallback));
			PopupModeProperty = DependencyProperty.Register("PopupMode", typeof(PopupBoxPopupMode), typeof(PopupBox), new PropertyMetadata(PopupBoxPopupMode.Click));
			UnfurlOrientationProperty = DependencyProperty.Register("UnfurlOrientation", typeof(Orientation), typeof(PopupBox), new PropertyMetadata(Orientation.Vertical));
			ToggleCheckedContentClickEvent = EventManager.RegisterRoutedEvent("ToggleCheckedContentClick", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(PopupBox));
			OpenedEvent = EventManager.RegisterRoutedEvent("Opened", RoutingStrategy.Bubble, typeof(EventHandler), typeof(PopupBox));
			ClosedEvent = EventManager.RegisterRoutedEvent("Closed", RoutingStrategy.Bubble, typeof(EventHandler), typeof(PopupBox));
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(PopupBox), new FrameworkPropertyMetadata(typeof(PopupBox)));
			ToolTipService.IsEnabledProperty.OverrideMetadata(typeof(PopupBox), new FrameworkPropertyMetadata(null, CoerceToolTipIsEnabled));
			EventManager.RegisterClassHandler(typeof(PopupBox), Mouse.LostMouseCaptureEvent, new MouseEventHandler(OnLostMouseCapture));
			EventManager.RegisterClassHandler(typeof(PopupBox), Mouse.MouseDownEvent, new MouseButtonEventHandler(OnMouseButtonDown), true);
		}

		public PopupBox()
		{
			base.LayoutUpdated += OnLayoutUpdated;
		}

		private static void IsPopupOpenPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
		{
			PopupBox popupBox = (PopupBox)dependencyObject;
			bool flag = (bool)dependencyPropertyChangedEventArgs.NewValue;
			if (popupBox.PopupMode == PopupBoxPopupMode.Click)
			{
				if (flag)
				{
					Mouse.Capture(popupBox, CaptureMode.SubTree);
				}
				else
				{
					Mouse.Capture(null);
				}
			}
			popupBox.AnimateChildrenIn(!flag);
			PopupEx popup = popupBox._popup;
			if (popup != null)
			{
				popup.RefreshPosition();
			}
			VisualStateManager.GoToState(popupBox, flag ? "IsOpen" : "IsClosed", true);
			if (flag)
			{
				popupBox.OnOpened();
			}
			else
			{
				popupBox.OnClosed();
			}
		}

		private static void PlacementModePropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
		{
			PopupEx popup = ((PopupBox)dependencyObject)._popup;
			if (popup != null)
			{
				popup.RefreshPosition();
			}
		}

		protected virtual void OnToggleCheckedContentClick()
		{
			RoutedEventArgs e = new RoutedEventArgs(ToggleCheckedContentClickEvent, this);
			RaiseEvent(e);
		}

		protected virtual void OnOpened()
		{
			RoutedEventArgs e = new RoutedEventArgs(OpenedEvent, this);
			RaiseEvent(e);
		}

		protected virtual void OnClosed()
		{
			RoutedEventArgs e = new RoutedEventArgs(ClosedEvent, this);
			RaiseEvent(e);
		}

		public override void OnApplyTemplate()
		{
			if (_popup != null)
			{
				_popup.Loaded -= PopupOnLoaded;
			}
			if (_toggleButton != null)
			{
				_toggleButton.PreviewMouseLeftButtonUp -= ToggleButtonOnPreviewMouseLeftButtonUp;
			}
			base.OnApplyTemplate();
			_popup = GetTemplateChild("PART_Popup") as PopupEx;
			_popupContentControl = GetTemplateChild("PART_PopupContentControl") as ContentControl;
			_toggleButton = GetTemplateChild("PART_Toggle") as ToggleButton;
			if (_popup != null)
			{
				_popup.Loaded += PopupOnLoaded;
			}
			if (_toggleButton != null)
			{
				_toggleButton.PreviewMouseLeftButtonUp += ToggleButtonOnPreviewMouseLeftButtonUp;
			}
			VisualStateManager.GoToState(this, IsPopupOpen ? "IsOpen" : "IsClosed", false);
		}

		protected override void OnIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs e)
		{
			base.OnIsKeyboardFocusWithinChanged(e);
			if (IsPopupOpen && !base.IsKeyboardFocusWithin)
			{
				Close();
			}
		}

		protected override void OnMouseEnter(MouseEventArgs e)
		{
			if (base.IsEnabled && base.IsLoaded && (PopupMode == PopupBoxPopupMode.MouseOverEager || PopupMode == PopupBoxPopupMode.MouseOver))
			{
				if (_popupContentControl != null)
				{
					PresentationSource presentationSource = PresentationSource.FromVisual(_popupContentControl);
					if (presentationSource != null)
					{
						Point point = _popupContentControl.PointToScreen(default(Point));
						point.Offset(0.0 - _popupContentControl.Margin.Left, 0.0 - _popupContentControl.Margin.Top);
						Point point2 = PointToScreen(_popupPointFromLastRequest);
						if (Math.Abs(point.X - point2.X) > base.ActualWidth / 3.0 || Math.Abs(point.Y - point2.Y) > base.ActualHeight / 3.0)
						{
							return;
						}
					}
				}
				SetCurrentValue(IsPopupOpenProperty, true);
			}
			base.OnMouseEnter(e);
		}

		private void OnLayoutUpdated(object sender, EventArgs eventArgs)
		{
			if (_popupContentControl != null && _popup != null && (PopupMode == PopupBoxPopupMode.MouseOver || PopupMode == PopupBoxPopupMode.MouseOverEager))
			{
				Point point = _popupContentControl.TranslatePoint(default(Point), this);
				if (point != _lastRelativePositon)
				{
					_popup.RefreshPosition();
					_lastRelativePositon = _popupContentControl.TranslatePoint(default(Point), this);
				}
			}
		}

		protected override void OnMouseLeave(MouseEventArgs e)
		{
			if (PopupMode == PopupBoxPopupMode.MouseOverEager || PopupMode == PopupBoxPopupMode.MouseOver)
			{
				Close();
			}
			base.OnMouseEnter(e);
		}

		protected void Close()
		{
			if (IsPopupOpen)
			{
				SetCurrentValue(IsPopupOpenProperty, false);
			}
		}

		private CustomPopupPlacement[] GetPopupPlacement(Size popupSize, Size targetSize, Point offset)
		{
			if (base.FlowDirection == FlowDirection.RightToLeft)
			{
				offset.X += targetSize.Width / 2.0;
			}
			double x;
			double y;
			switch (PlacementMode)
			{
			case PopupBoxPlacementMode.BottomAndAlignLeftEdges:
				x = 0.0 - Math.Abs(offset.X * 3.0);
				y = targetSize.Height - Math.Abs(offset.Y);
				break;
			case PopupBoxPlacementMode.BottomAndAlignRightEdges:
				x = 0.0 - popupSize.Width + targetSize.Width - offset.X;
				y = targetSize.Height - Math.Abs(offset.Y);
				break;
			case PopupBoxPlacementMode.BottomAndAlignCentres:
				x = targetSize.Width / 2.0 - popupSize.Width / 2.0 - Math.Abs(offset.X * 2.0);
				y = targetSize.Height - Math.Abs(offset.Y);
				break;
			case PopupBoxPlacementMode.TopAndAlignLeftEdges:
				x = 0.0 - Math.Abs(offset.X * 3.0);
				y = 0.0 - popupSize.Height - Math.Abs(offset.Y * 2.0);
				break;
			case PopupBoxPlacementMode.TopAndAlignRightEdges:
				x = 0.0 - popupSize.Width + targetSize.Width - offset.X;
				y = 0.0 - popupSize.Height - Math.Abs(offset.Y * 2.0);
				break;
			case PopupBoxPlacementMode.TopAndAlignCentres:
				x = targetSize.Width / 2.0 - popupSize.Width / 2.0 - Math.Abs(offset.X * 2.0);
				y = 0.0 - popupSize.Height - Math.Abs(offset.Y * 2.0);
				break;
			case PopupBoxPlacementMode.LeftAndAlignTopEdges:
				x = 0.0 - popupSize.Width - Math.Abs(offset.X * 2.0);
				y = 0.0 - Math.Abs(offset.Y * 3.0);
				break;
			case PopupBoxPlacementMode.LeftAndAlignBottomEdges:
				x = 0.0 - popupSize.Width - Math.Abs(offset.X * 2.0);
				y = 0.0 - (popupSize.Height - targetSize.Height);
				break;
			case PopupBoxPlacementMode.LeftAndAlignMiddles:
				x = 0.0 - popupSize.Width - Math.Abs(offset.X * 2.0);
				y = targetSize.Height / 2.0 - popupSize.Height / 2.0 - Math.Abs(offset.Y * 2.0);
				break;
			case PopupBoxPlacementMode.RightAndAlignTopEdges:
				x = targetSize.Width;
				y = 0.0 - Math.Abs(offset.X * 3.0);
				break;
			case PopupBoxPlacementMode.RightAndAlignBottomEdges:
				x = targetSize.Width;
				y = 0.0 - (popupSize.Height - targetSize.Height);
				break;
			case PopupBoxPlacementMode.RightAndAlignMiddles:
				x = targetSize.Width;
				y = targetSize.Height / 2.0 - popupSize.Height / 2.0 - Math.Abs(offset.Y * 2.0);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			_popupPointFromLastRequest = new Point(x, y);
			return new CustomPopupPlacement[1]
			{
				new CustomPopupPlacement(_popupPointFromLastRequest, PopupPrimaryAxis.Horizontal)
			};
		}

		private void AnimateChildrenIn(bool reverse)
		{
			if (_popupContentControl == null || VisualTreeHelper.GetChildrenCount(_popupContentControl) != 1)
			{
				return;
			}
			ContentPresenter node = VisualTreeHelper.GetChild(_popupContentControl, 0) as ContentPresenter;
			IEnumerable<ButtonBase> enumerable = node.VisualDepthFirstTraversal().OfType<ButtonBase>();
			double num;
			if (PlacementMode == PopupBoxPlacementMode.TopAndAlignCentres || PlacementMode == PopupBoxPlacementMode.TopAndAlignLeftEdges || PlacementMode == PopupBoxPlacementMode.TopAndAlignRightEdges || PlacementMode == PopupBoxPlacementMode.LeftAndAlignBottomEdges || PlacementMode == PopupBoxPlacementMode.RightAndAlignBottomEdges || (UnfurlOrientation == Orientation.Horizontal && (PlacementMode == PopupBoxPlacementMode.LeftAndAlignBottomEdges || PlacementMode == PopupBoxPlacementMode.LeftAndAlignMiddles || PlacementMode == PopupBoxPlacementMode.LeftAndAlignTopEdges)))
			{
				enumerable = enumerable.Reverse();
				num = 80.0;
			}
			else
			{
				num = -80.0;
			}
			string path = "(UIElement.RenderTransform).(TransformGroup.Children)[1].(TranslateTransform." + ((UnfurlOrientation == Orientation.Horizontal) ? "X)" : "Y)");
			SineEase easingFunction = new SineEase();
			int num2 = 0;
			foreach (ButtonBase item in enumerable)
			{
				int num3 = num2++ * 20;
				double value = (double)num3 + 200.0;
				KeyTime keyTime = KeyTime.FromPercent(0.0);
				KeyTime keyTime2 = KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(num3));
				KeyTime keyTime3 = KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(value));
				double num4 = num * (double)num2;
				TranslateTransform translateTransform = new TranslateTransform((UnfurlOrientation == Orientation.Vertical) ? 0.0 : num4, (UnfurlOrientation == Orientation.Vertical) ? num4 : 0.0);
				TransformGroup transformGroup = new TransformGroup();
				transformGroup.Children = new TransformCollection(new Transform[2]
				{
					new ScaleTransform(0.0, 0.0),
					translateTransform
				});
				TransformGroup renderTransform = transformGroup;
				item.SetCurrentValue(UIElement.RenderTransformOriginProperty, new Point(0.5, 0.5));
				item.RenderTransform = renderTransform;
				DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames();
				doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(0.0, keyTime, easingFunction));
				doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame(0.0, keyTime2, easingFunction));
				doubleAnimationUsingKeyFrames.KeyFrames.Add(new EasingDoubleKeyFrame((double)item.GetAnimationBaseValue(UIElement.OpacityProperty), keyTime3, easingFunction));
				Storyboard.SetTargetProperty(doubleAnimationUsingKeyFrames, new PropertyPath("Opacity"));
				Storyboard.SetTarget(doubleAnimationUsingKeyFrames, item);
				DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames2 = new DoubleAnimationUsingKeyFrames();
				doubleAnimationUsingKeyFrames2.KeyFrames.Add(new EasingDoubleKeyFrame(0.0, keyTime, easingFunction));
				doubleAnimationUsingKeyFrames2.KeyFrames.Add(new EasingDoubleKeyFrame(0.0, keyTime2, easingFunction));
				doubleAnimationUsingKeyFrames2.KeyFrames.Add(new EasingDoubleKeyFrame(1.0, keyTime3, easingFunction));
				Storyboard.SetTargetProperty(doubleAnimationUsingKeyFrames2, new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[0].(ScaleTransform.ScaleX)"));
				Storyboard.SetTarget(doubleAnimationUsingKeyFrames2, item);
				DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames3 = new DoubleAnimationUsingKeyFrames();
				doubleAnimationUsingKeyFrames3.KeyFrames.Add(new EasingDoubleKeyFrame(0.0, keyTime, easingFunction));
				doubleAnimationUsingKeyFrames3.KeyFrames.Add(new EasingDoubleKeyFrame(0.0, keyTime2, easingFunction));
				doubleAnimationUsingKeyFrames3.KeyFrames.Add(new EasingDoubleKeyFrame(1.0, keyTime3, easingFunction));
				Storyboard.SetTargetProperty(doubleAnimationUsingKeyFrames3, new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[0].(ScaleTransform.ScaleY)"));
				Storyboard.SetTarget(doubleAnimationUsingKeyFrames3, item);
				DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames4 = new DoubleAnimationUsingKeyFrames();
				doubleAnimationUsingKeyFrames4.KeyFrames.Add(new EasingDoubleKeyFrame(num4, keyTime, easingFunction));
				doubleAnimationUsingKeyFrames4.KeyFrames.Add(new EasingDoubleKeyFrame(num4, keyTime2, easingFunction));
				doubleAnimationUsingKeyFrames4.KeyFrames.Add(new EasingDoubleKeyFrame(0.0, keyTime3, easingFunction));
				Storyboard.SetTargetProperty(doubleAnimationUsingKeyFrames4, new PropertyPath(path));
				Storyboard.SetTarget(doubleAnimationUsingKeyFrames4, item);
				Storyboard storyboard = new Storyboard();
				storyboard.Children.Add(doubleAnimationUsingKeyFrames);
				storyboard.Children.Add(doubleAnimationUsingKeyFrames2);
				storyboard.Children.Add(doubleAnimationUsingKeyFrames3);
				storyboard.Children.Add(doubleAnimationUsingKeyFrames4);
				if (reverse)
				{
					storyboard.AutoReverse = true;
					storyboard.Begin();
					storyboard.Seek(TimeSpan.FromMilliseconds(value));
					storyboard.Resume();
				}
				else
				{
					storyboard.Begin();
				}
			}
		}

		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		private static extern IntPtr GetCapture();

		private static void OnLostMouseCapture(object sender, MouseEventArgs e)
		{
			PopupBox popupBox = (PopupBox)sender;
			if (object.Equals(Mouse.Captured, popupBox))
			{
				return;
			}
			if (object.Equals(e.OriginalSource, popupBox))
			{
				if ((Mouse.Captured == null || popupBox._popup == null) && !(Mouse.Captured as DependencyObject).IsDescendantOf(popupBox._popup))
				{
					popupBox.Close();
				}
			}
			else if ((Mouse.Captured as DependencyObject).GetVisualAncestry().Contains(popupBox._popup.Child))
			{
				if (popupBox.IsPopupOpen && Mouse.Captured == null && !(GetCapture() != IntPtr.Zero))
				{
					Mouse.Capture(popupBox, CaptureMode.SubTree);
					e.Handled = true;
				}
			}
			else if (popupBox.StaysOpen && popupBox.IsPopupOpen)
			{
				if (!(GetCapture() != IntPtr.Zero))
				{
					Mouse.Capture(popupBox, CaptureMode.SubTree);
					e.Handled = true;
				}
			}
			else
			{
				popupBox.Close();
			}
		}

		private static void OnMouseButtonDown(object sender, MouseButtonEventArgs e)
		{
			PopupBox popupBox = (PopupBox)sender;
			if (!popupBox.IsKeyboardFocusWithin)
			{
				popupBox.Focus();
			}
			e.Handled = true;
			if (Mouse.Captured == popupBox && e.OriginalSource == popupBox)
			{
				popupBox.Close();
			}
		}

		protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
		{
			if (IsPopupOpen && !StaysOpen)
			{
				Close();
				e.Handled = true;
			}
			else
			{
				base.OnMouseLeftButtonUp(e);
			}
		}

		private void PopupOnLoaded(object sender, RoutedEventArgs routedEventArgs)
		{
			if (PopupMode == PopupBoxPopupMode.MouseOverEager)
			{
				_popup.IsOpen = true;
			}
		}

		private void ToggleButtonOnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs mouseButtonEventArgs)
		{
			if (PopupMode == PopupBoxPopupMode.Click || !IsPopupOpen)
			{
				return;
			}
			if (ToggleCheckedContent != null)
			{
				OnToggleCheckedContentClick();
				if (ToggleCheckedContentCommand != null && ToggleCheckedContentCommand.CanExecute(ToggleCheckedContentCommandParameter))
				{
					ToggleCheckedContentCommand.Execute(ToggleCheckedContentCommandParameter);
				}
			}
			Close();
			Mouse.Capture(null);
			mouseButtonEventArgs.Handled = true;
		}

		private static object CoerceToolTipIsEnabled(DependencyObject dependencyObject, object value)
		{
			PopupBox popupBox = (PopupBox)dependencyObject;
			return popupBox.IsPopupOpen ? ((object)false) : value;
		}
	}
}
