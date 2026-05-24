using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace WpfThemes.Controls
{
	public class ComboBoxPopup : Popup
	{
		private struct PositioningData
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly Visual _003CMainVisual_003Ek__BackingField;

			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly double _003COffsetX_003Ek__BackingField;

			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly double _003CNewUpY_003Ek__BackingField;

			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly double _003CNewDownY_003Ek__BackingField;

			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly Size _003CPopupSize_003Ek__BackingField;

			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly Size _003CTargetSize_003Ek__BackingField;

			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly double _003CLocationX_003Ek__BackingField;

			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly double _003CLocationY_003Ek__BackingField;

			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly double _003CScreenHeight_003Ek__BackingField;

			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly double _003CScreenWidth_003Ek__BackingField;

			public Visual MainVisual
			{
				[CompilerGenerated]
				get
				{
					return _003CMainVisual_003Ek__BackingField;
				}
			}

			public double OffsetX
			{
				[CompilerGenerated]
				get
				{
					return _003COffsetX_003Ek__BackingField;
				}
			}

			public double NewUpY
			{
				[CompilerGenerated]
				get
				{
					return _003CNewUpY_003Ek__BackingField;
				}
			}

			public double NewDownY
			{
				[CompilerGenerated]
				get
				{
					return _003CNewDownY_003Ek__BackingField;
				}
			}

			public double RealOffsetX
			{
				get
				{
					return (PopupSize.Width - TargetSize.Width) / 2.0;
				}
			}

			public Size PopupSize
			{
				[CompilerGenerated]
				get
				{
					return _003CPopupSize_003Ek__BackingField;
				}
			}

			public Size TargetSize
			{
				[CompilerGenerated]
				get
				{
					return _003CTargetSize_003Ek__BackingField;
				}
			}

			public double LocationX
			{
				[CompilerGenerated]
				get
				{
					return _003CLocationX_003Ek__BackingField;
				}
			}

			public double LocationY
			{
				[CompilerGenerated]
				get
				{
					return _003CLocationY_003Ek__BackingField;
				}
			}

			public double ScreenHeight
			{
				[CompilerGenerated]
				get
				{
					return _003CScreenHeight_003Ek__BackingField;
				}
			}

			public double ScreenWidth
			{
				[CompilerGenerated]
				get
				{
					return _003CScreenWidth_003Ek__BackingField;
				}
			}

			public PositioningData(Visual mainVisual, double offsetX, double newUpY, double newDownY, Size popupSize, Size targetSize, double locationX, double locationY, double screenHeight, double screenWidth)
			{
				_003CMainVisual_003Ek__BackingField = mainVisual;
				_003COffsetX_003Ek__BackingField = offsetX;
				_003CNewUpY_003Ek__BackingField = newUpY;
				_003CNewDownY_003Ek__BackingField = newDownY;
				_003CPopupSize_003Ek__BackingField = popupSize;
				_003CTargetSize_003Ek__BackingField = targetSize;
				_003CLocationX_003Ek__BackingField = locationX;
				_003CLocationY_003Ek__BackingField = locationY;
				_003CScreenWidth_003Ek__BackingField = screenWidth;
				_003CScreenHeight_003Ek__BackingField = screenHeight;
			}
		}

		public static readonly DependencyProperty UpContentTemplateProperty = DependencyProperty.Register("UpContentTemplate", typeof(ControlTemplate), typeof(ComboBoxPopup), new UIPropertyMetadata(null, CreateTemplatePropertyChangedCallback(ComboBoxPopupPlacement.Classic)));

		public static readonly DependencyProperty DownContentTemplateProperty = DependencyProperty.Register("DownContentTemplate", typeof(ControlTemplate), typeof(ComboBoxPopup), new UIPropertyMetadata(null, CreateTemplatePropertyChangedCallback(ComboBoxPopupPlacement.Down)));

		public static readonly DependencyProperty ClassicContentTemplateProperty = DependencyProperty.Register("ClassicContentTemplate", typeof(ControlTemplate), typeof(ComboBoxPopup), new UIPropertyMetadata(null, CreateTemplatePropertyChangedCallback(ComboBoxPopupPlacement.Up)));

		public static readonly DependencyProperty UpVerticalOffsetProperty = DependencyProperty.Register("UpVerticalOffset", typeof(double), typeof(ComboBoxPopup), new PropertyMetadata(0.0));

		public static readonly DependencyProperty DownVerticalOffsetProperty = DependencyProperty.Register("DownVerticalOffset", typeof(double), typeof(ComboBoxPopup), new PropertyMetadata(0.0));

		public static readonly DependencyProperty PopupPlacementProperty = DependencyProperty.Register("PopupPlacement", typeof(ComboBoxPopupPlacement), typeof(ComboBoxPopup), new PropertyMetadata(ComboBoxPopupPlacement.Undefined, PopupPlacementPropertyChangedCallback));

		private static readonly DependencyPropertyKey BackgroundPropertyKey = DependencyProperty.RegisterReadOnly("Background", typeof(Brush), typeof(ComboBoxPopup), new PropertyMetadata((object)null));

		public static readonly DependencyProperty BackgroundProperty = BackgroundPropertyKey.DependencyProperty;

		public static readonly DependencyProperty DefaultVerticalOffsetProperty = DependencyProperty.Register("DefaultVerticalOffset", typeof(double), typeof(ComboBoxPopup), new PropertyMetadata(0.0));

		public static readonly DependencyProperty VisiblePlacementWidthProperty = DependencyProperty.Register("VisiblePlacementWidth", typeof(double), typeof(ComboBoxPopup), new PropertyMetadata(0.0));

		public static readonly DependencyProperty ClassicModeProperty = DependencyProperty.Register("ClassicMode", typeof(bool), typeof(ComboBoxPopup), new FrameworkPropertyMetadata(true));

		public ControlTemplate UpContentTemplate
		{
			get
			{
				return (ControlTemplate)GetValue(UpContentTemplateProperty);
			}
			set
			{
				SetValue(UpContentTemplateProperty, value);
			}
		}

		public ControlTemplate DownContentTemplate
		{
			get
			{
				return (ControlTemplate)GetValue(DownContentTemplateProperty);
			}
			set
			{
				SetValue(DownContentTemplateProperty, value);
			}
		}

		public ControlTemplate ClassicContentTemplate
		{
			get
			{
				return (ControlTemplate)GetValue(ClassicContentTemplateProperty);
			}
			set
			{
				SetValue(ClassicContentTemplateProperty, value);
			}
		}

		public double UpVerticalOffset
		{
			get
			{
				return (double)GetValue(UpVerticalOffsetProperty);
			}
			set
			{
				SetValue(UpVerticalOffsetProperty, value);
			}
		}

		public double DownVerticalOffset
		{
			get
			{
				return (double)GetValue(DownVerticalOffsetProperty);
			}
			set
			{
				SetValue(DownVerticalOffsetProperty, value);
			}
		}

		public ComboBoxPopupPlacement PopupPlacement
		{
			get
			{
				return (ComboBoxPopupPlacement)GetValue(PopupPlacementProperty);
			}
			set
			{
				SetValue(PopupPlacementProperty, value);
			}
		}

		public Brush Background
		{
			get
			{
				return (Brush)GetValue(BackgroundProperty);
			}
			private set
			{
				SetValue(BackgroundPropertyKey, value);
			}
		}

		public double DefaultVerticalOffset
		{
			get
			{
				return (double)GetValue(DefaultVerticalOffsetProperty);
			}
			set
			{
				SetValue(DefaultVerticalOffsetProperty, value);
			}
		}

		public double VisiblePlacementWidth
		{
			get
			{
				return (double)GetValue(VisiblePlacementWidthProperty);
			}
			set
			{
				SetValue(VisiblePlacementWidthProperty, value);
			}
		}

		public bool ClassicMode
		{
			get
			{
				return (bool)GetValue(ClassicModeProperty);
			}
			set
			{
				SetValue(ClassicModeProperty, value);
			}
		}

		public ComboBoxPopup()
		{
			base.CustomPopupPlacementCallback = ComboBoxCustomPopupPlacementCallback;
			DependencyPropertyDescriptor childPropertyDescriptor = DependencyPropertyDescriptor.FromProperty(Popup.ChildProperty, typeof(ComboBoxPopup));
			EventHandler childChangedHandler = delegate
			{
				if (PopupPlacement != 0)
				{
					UpdateChildTemplate(PopupPlacement);
				}
			};
			base.Loaded += delegate
			{
				childPropertyDescriptor.AddValueChanged(this, childChangedHandler);
			};
			base.Unloaded += delegate
			{
				childPropertyDescriptor.RemoveValueChanged(this, childChangedHandler);
			};
		}

		private void SetupBackground(IEnumerable<DependencyObject> visualAncestry)
		{
			Brush brush = visualAncestry.Select(delegate(DependencyObject v)
			{
				Control obj = v as Control;
				object obj2 = ((obj != null) ? obj.Background : null);
				if (obj2 == null)
				{
					Panel obj3 = v as Panel;
					obj2 = ((obj3 != null) ? obj3.Background : null);
					if (obj2 == null)
					{
						Border obj4 = v as Border;
						obj2 = ((obj4 != null) ? obj4.Background : null);
					}
				}
				return (Brush)obj2;
			}).FirstOrDefault((Brush v) => v != null && !object.Equals(v, Brushes.Transparent) && v is SolidColorBrush);
			if (brush != null)
			{
				Background = brush;
			}
		}

		private void SetupVisiblePlacementWidth(IEnumerable<DependencyObject> visualAncestry)
		{
			ComboBox parent = visualAncestry.OfType<ComboBox>().First();
			VisiblePlacementWidth = TreeHelper.GetVisibleWidth((FrameworkElement)base.PlacementTarget, parent);
		}

		private CustomPopupPlacement[] ComboBoxCustomPopupPlacementCallback(Size popupSize, Size targetSize, Point offset)
		{
			List<DependencyObject> visualAncestry = base.PlacementTarget.GetVisualAncestry().ToList();
			SetupBackground(visualAncestry);
			SetupVisiblePlacementWidth(visualAncestry);
			PositioningData positioningData = GetPositioningData(visualAncestry, popupSize, targetSize, offset);
			bool flag = positioningData.LocationY + positioningData.PopupSize.Height > positioningData.ScreenHeight;
			if (ClassicMode || positioningData.LocationX + positioningData.PopupSize.Width - positioningData.RealOffsetX > positioningData.ScreenWidth || positioningData.LocationX - positioningData.RealOffsetX < 0.0 || (!flag && positioningData.LocationY - Math.Abs(positioningData.NewDownY) < 0.0))
			{
				SetCurrentValue(PopupPlacementProperty, ComboBoxPopupPlacement.Classic);
				return new CustomPopupPlacement[1] { GetClassicPopupPlacement(this, positioningData) };
			}
			if (flag)
			{
				SetCurrentValue(PopupPlacementProperty, ComboBoxPopupPlacement.Up);
				return new CustomPopupPlacement[1] { GetUpPopupPlacement(positioningData) };
			}
			SetCurrentValue(PopupPlacementProperty, ComboBoxPopupPlacement.Down);
			return new CustomPopupPlacement[1] { GetDownPopupPlacement(positioningData) };
		}

		private void SetChildTemplateIfNeed(ControlTemplate template)
		{
			ContentControl contentControl = base.Child as ContentControl;
			if (contentControl != null && contentControl.Template != template)
			{
				contentControl.Template = template;
			}
		}

		private PositioningData GetPositioningData(IEnumerable<DependencyObject> visualAncestry, Size popupSize, Size targetSize, Point offset)
		{
			Point point = base.PlacementTarget.PointToScreen(new Point(0.0, 0.0));
			Visual visual = visualAncestry.OfType<Visual>().LastOrDefault();
			if (visual == null)
			{
				throw new ArgumentException("visualAncestry must contains unless one Visual control inside.");
			}
			Screen screen = Screen.FromPoint(point);
			int num = (int)DpiHelper.TransformToDeviceX(visual, (int)screen.Bounds.Width);
			int num2 = (int)DpiHelper.TransformToDeviceY(visual, (int)screen.Bounds.Height);
			int num3 = (int)(point.X - screen.Bounds.X) % num;
			int num4 = (int)(point.Y - screen.Bounds.Y) % num2;
			double num5 = DpiHelper.TransformToDeviceY(visual, UpVerticalOffset);
			double newUpY = num5 - popupSize.Height + targetSize.Height;
			double newDownY = DpiHelper.TransformToDeviceY(visual, DownVerticalOffset);
			double offsetX = ((base.FlowDirection != 0) ? DpiHelper.TransformToDeviceX(visual, offset.X - targetSize.Width - 20.0) : DpiHelper.TransformToDeviceX(visual, offset.X));
			return new PositioningData(visual, offsetX, newUpY, newDownY, popupSize, targetSize, num3, num4, num2, num);
		}

		private static PropertyChangedCallback CreateTemplatePropertyChangedCallback(ComboBoxPopupPlacement popupPlacement)
		{
			return delegate(DependencyObject d, DependencyPropertyChangedEventArgs e)
			{
				ComboBoxPopup comboBoxPopup = d as ComboBoxPopup;
				if (comboBoxPopup != null)
				{
					ControlTemplate controlTemplate = e.NewValue as ControlTemplate;
					if (controlTemplate != null && comboBoxPopup.PopupPlacement == popupPlacement)
					{
						comboBoxPopup.SetChildTemplateIfNeed(controlTemplate);
					}
				}
			};
		}

		private void UpdateChildTemplate(ComboBoxPopupPlacement placement)
		{
			switch (placement)
			{
			case ComboBoxPopupPlacement.Classic:
				SetChildTemplateIfNeed(ClassicContentTemplate);
				break;
			case ComboBoxPopupPlacement.Down:
				SetChildTemplateIfNeed(DownContentTemplate);
				break;
			case ComboBoxPopupPlacement.Up:
				SetChildTemplateIfNeed(UpContentTemplate);
				break;
			}
		}

		private static void PopupPlacementPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ComboBoxPopup comboBoxPopup = d as ComboBoxPopup;
			if (comboBoxPopup != null && e.NewValue is ComboBoxPopupPlacement)
			{
				ComboBoxPopupPlacement placement = (ComboBoxPopupPlacement)e.NewValue;
				comboBoxPopup.UpdateChildTemplate(placement);
			}
		}

		private static CustomPopupPlacement GetClassicPopupPlacement(ComboBoxPopup popup, PositioningData data)
		{
			double num = DpiHelper.TransformToDeviceY(data.MainVisual, popup.DefaultVerticalOffset);
			double y = ((data.LocationY + data.PopupSize.Height > data.ScreenHeight) ? (0.0 - (num + data.PopupSize.Height)) : (num + data.TargetSize.Height));
			return new CustomPopupPlacement(new Point(data.OffsetX, y), PopupPrimaryAxis.Horizontal);
		}

		private static CustomPopupPlacement GetDownPopupPlacement(PositioningData data)
		{
			return new CustomPopupPlacement(new Point(data.OffsetX, data.NewDownY), PopupPrimaryAxis.None);
		}

		private static CustomPopupPlacement GetUpPopupPlacement(PositioningData data)
		{
			return new CustomPopupPlacement(new Point(data.OffsetX, data.NewUpY), PopupPrimaryAxis.None);
		}
	}
}
