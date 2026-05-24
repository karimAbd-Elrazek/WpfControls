using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ControlzEx.Native;
using ControlzEx.Standard;
using ControlzEx.Windows.Shell;
using Localization;
using Microsoft.Xaml.Behaviors;
using WpfThemes.Behaviours;
using WpfThemes.Controls.Dialogs;
using WpfThemes.Controls.Helpers;

namespace WpfThemes.Controls
{
	[TemplatePart(Name = "PART_Icon", Type = typeof(Rectangle))]
	[TemplatePart(Name = "PART_TitleBar", Type = typeof(UIElement))]
	[TemplatePart(Name = "PART_WindowTitleBackground", Type = typeof(UIElement))]
	[TemplatePart(Name = "PART_WindowTitleThumb", Type = typeof(Thumb))]
	[TemplatePart(Name = "PART_FlyoutModalDragMoveThumb", Type = typeof(Thumb))]
	[TemplatePart(Name = "PART_LeftWindowCommands", Type = typeof(WindowCommands))]
	[TemplatePart(Name = "PART_RightWindowCommands", Type = typeof(WindowCommands))]
	[TemplatePart(Name = "PART_WindowButtonCommands", Type = typeof(WindowButtonCommands))]
	[TemplatePart(Name = "PART_OverlayBox", Type = typeof(Border))]
	[TemplatePart(Name = "PART_ActiveDialogContainer", Type = typeof(Grid))]
	[TemplatePart(Name = "PART_InactiveDialogsContainer", Type = typeof(Grid))]
	[TemplatePart(Name = "PART_FlyoutModal", Type = typeof(Rectangle))]
	[TemplatePart(Name = "PART_NotificationGrid", Type = typeof(Grid))]
	[TemplatePart(Name = "PART_Border", Type = typeof(Border))]
	public class ThemedWindow : Window
	{
		public class FlyoutStatusChangedRoutedEventArgs : RoutedEventArgs
		{
			public Flyout ChangedFlyout { get; internal set; }

			internal FlyoutStatusChangedRoutedEventArgs(RoutedEvent rEvent, object source)
				: base(rEvent, source)
			{
			}
		}

		private const string PART_Icon = "PART_Icon";

		private const string PART_TitleBar = "PART_TitleBar";

		private const string PART_WindowTitleBackground = "PART_WindowTitleBackground";

		private const string PART_WindowTitleThumb = "PART_WindowTitleThumb";

		private const string PART_FlyoutModalDragMoveThumb = "PART_FlyoutModalDragMoveThumb";

		private const string PART_LeftWindowCommands = "PART_LeftWindowCommands";

		private const string PART_RightWindowCommands = "PART_RightWindowCommands";

		private const string PART_WindowButtonCommands = "PART_WindowButtonCommands";

		private const string PART_OverlayBox = "PART_OverlayBox";

		private const string PART_ActiveDialogContainer = "PART_ActiveDialogContainer";

		private const string PART_InactiveDialogsContainer = "PART_InactiveDialogsContainer";

		private const string PART_FlyoutModal = "PART_FlyoutModal";

		private const string PART_Content = "PART_Content";

		private const string PART_NotificationGrid = "PART_NotificationGrid";

		private const string PART_Border = "PART_Border";

		private FrameworkElement _icon;

		private Rectangle _logoIcon;

		private UIElement _titleBar;

		private UIElement _titleBarBackground;

		private Thumb _windowTitleThumb;

		private Thumb _flyoutModalDragMoveThumb;

		private IInputElement _restoreFocus;

		private Border _border;

		internal ContentPresenter LeftWindowCommandsPresenter;

		internal ContentPresenter RightWindowCommandsPresenter;

		internal ContentPresenter WindowButtonCommandsPresenter;

		internal Border OverlayBox;

		internal Grid ActiveDialogContainer;

		internal Grid InactiveDialogContainer;

		private Storyboard _overlayStoryboard;

		private Rectangle _flyoutModal;

		private Grid _notificationGrid;

		private Brush _initBorderBrush;

		private WindowState _lastWindowState;

		public static readonly DependencyProperty EnableIndeterminateProgressProperty;

		[Obsolete]
		public static readonly DependencyProperty WindowTransitionsEnabledProperty;

		public static readonly DependencyProperty TitleAlignmentProperty;

		public static readonly DependencyProperty TitleCharacterCasingProperty;

		public static readonly DependencyProperty TitleTemplateProperty;

		public static readonly DependencyProperty TitleBarHeightProperty;

		public static readonly DependencyProperty WindowTitleBrushProperty;

		public static readonly DependencyProperty TitleForegroundProperty;

		public static readonly DependencyProperty NonActiveBorderBrushProperty;

		public static readonly DependencyProperty NonActiveWindowTitleBrushProperty;

		public static readonly DependencyProperty OverlayBrushProperty;

		public static readonly DependencyProperty OverlayOpacityProperty;

		public static readonly DependencyProperty OverlayFadeInProperty;

		public static readonly DependencyProperty OverlayFadeOutProperty;

		public static readonly DependencyProperty LeftWindowCommandsProperty;

		public static readonly DependencyProperty RightWindowCommandsProperty;

		public static readonly DependencyProperty WindowButtonCommandsProperty;

		public static readonly DependencyProperty LeftWindowCommandsOverlayBehaviorProperty;

		public static readonly DependencyProperty RightWindowCommandsOverlayBehaviorProperty;

		public static readonly DependencyProperty WindowButtonCommandsOverlayBehaviorProperty;

		public static readonly DependencyPropertyKey IsAnyDialogOpenPropertyKey;

		public static readonly DependencyProperty IsAnyDialogOpenProperty;

		public static readonly DependencyProperty IgnoreTaskbarOnMaximizeProperty;

		public static readonly DependencyProperty ResizeBorderThicknessProperty;

		public static readonly DependencyProperty KeepBorderOnMaximizeProperty;

		public static readonly DependencyProperty TryToBeFlickerFreeProperty;

		public static readonly DependencyProperty OverrideDefaultWindowCommandsBrushProperty;

		public static readonly DependencyProperty IsMinButtonEnabledProperty;

		public static readonly DependencyProperty IsMaxRestoreButtonEnabledProperty;

		public static readonly DependencyProperty IsCloseButtonEnabledProperty;

		public static readonly DependencyPropertyKey IsCloseButtonEnabledWithDialogPropertyKey;

		public static readonly DependencyProperty IsCloseButtonEnabledWithDialogProperty;

		public static readonly DependencyProperty ShowMinButtonProperty;

		public static readonly DependencyProperty ShowMaxRestoreButtonProperty;

		public static readonly DependencyProperty ShowCloseButtonProperty;

		public static readonly DependencyProperty UseNoneWindowStyleProperty;

		public static readonly DependencyProperty ShowTitleBarProperty;

		public static readonly DependencyProperty ShowIconOnTitleBarProperty;

		public static readonly DependencyProperty IconOverlayBehaviorProperty;

		public static readonly DependencyProperty IsWindowDraggableProperty;

		public static readonly DependencyProperty ShowSystemMenuOnRightClickProperty;

		public static readonly RoutedEvent WindowTransitionCompletedEvent;

		public static readonly DependencyProperty SaveWindowPositionProperty;

		public static readonly DependencyProperty WindowPlacementSettingsProperty;

		public static readonly DependencyProperty ShowDialogsOverTitleBarProperty;

		public static readonly RoutedEvent FlyoutsStatusChangedEvent;

		public static readonly DependencyProperty FlyoutsProperty;

		public static readonly DependencyProperty MetroDialogOptionsProperty;

		public static readonly DependencyProperty CloseByEscapeProperty;

		public static readonly DependencyProperty NotificationContextProperty;

		protected override IEnumerator LogicalChildren
		{
			get
			{
				ArrayList arrayList = new ArrayList { base.Content };
				if (LeftWindowCommands != null)
				{
					arrayList.Add(LeftWindowCommands);
				}
				if (RightWindowCommands != null)
				{
					arrayList.Add(RightWindowCommands);
				}
				if (WindowButtonCommands != null)
				{
					arrayList.Add(WindowButtonCommands);
				}
				if (Flyouts != null)
				{
					arrayList.Add(Flyouts);
				}
				return arrayList.GetEnumerator();
			}
		}

		protected IntPtr CriticalHandle
		{
			get
			{
				object value = typeof(Window).GetProperty("CriticalHandle", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(this, new object[0]);
				return (IntPtr)value;
			}
		}

		public bool EnableIndeterminateProgress
		{
			get
			{
				return (bool)GetValue(EnableIndeterminateProgressProperty);
			}
			set
			{
				SetValue(EnableIndeterminateProgressProperty, value);
			}
		}

		[Obsolete]
		public bool WindowTransitionsEnabled
		{
			get
			{
				return (bool)GetValue(WindowTransitionsEnabledProperty);
			}
			set
			{
				SetValue(WindowTransitionsEnabledProperty, value);
			}
		}

		public HorizontalAlignment TitleAlignment
		{
			get
			{
				return (HorizontalAlignment)GetValue(TitleAlignmentProperty);
			}
			set
			{
				SetValue(TitleAlignmentProperty, value);
			}
		}

		public CharacterCasing TitleCharacterCasing
		{
			get
			{
				return (CharacterCasing)GetValue(TitleCharacterCasingProperty);
			}
			set
			{
				SetValue(TitleCharacterCasingProperty, value);
			}
		}

		public DataTemplate TitleTemplate
		{
			get
			{
				return (DataTemplate)GetValue(TitleTemplateProperty);
			}
			set
			{
				SetValue(TitleTemplateProperty, value);
			}
		}

		public int TitleBarHeight
		{
			get
			{
				return (int)GetValue(TitleBarHeightProperty);
			}
			set
			{
				SetValue(TitleBarHeightProperty, value);
			}
		}

		public Brush WindowTitleBrush
		{
			get
			{
				return (Brush)GetValue(WindowTitleBrushProperty);
			}
			set
			{
				SetValue(WindowTitleBrushProperty, value);
			}
		}

		public Brush TitleForeground
		{
			get
			{
				return (Brush)GetValue(TitleForegroundProperty);
			}
			set
			{
				SetValue(TitleForegroundProperty, value);
			}
		}

		public Brush NonActiveBorderBrush
		{
			get
			{
				return (Brush)GetValue(NonActiveBorderBrushProperty);
			}
			set
			{
				SetValue(NonActiveBorderBrushProperty, value);
			}
		}

		public Brush NonActiveWindowTitleBrush
		{
			get
			{
				return (Brush)GetValue(NonActiveWindowTitleBrushProperty);
			}
			set
			{
				SetValue(NonActiveWindowTitleBrushProperty, value);
			}
		}

		public Brush OverlayBrush
		{
			get
			{
				return (Brush)GetValue(OverlayBrushProperty);
			}
			set
			{
				SetValue(OverlayBrushProperty, value);
			}
		}

		public double OverlayOpacity
		{
			get
			{
				return (double)GetValue(OverlayOpacityProperty);
			}
			set
			{
				SetValue(OverlayOpacityProperty, value);
			}
		}

		public Storyboard OverlayFadeIn
		{
			get
			{
				return (Storyboard)GetValue(OverlayFadeInProperty);
			}
			set
			{
				SetValue(OverlayFadeInProperty, value);
			}
		}

		public Storyboard OverlayFadeOut
		{
			get
			{
				return (Storyboard)GetValue(OverlayFadeOutProperty);
			}
			set
			{
				SetValue(OverlayFadeOutProperty, value);
			}
		}

		public WindowCommands LeftWindowCommands
		{
			get
			{
				return (WindowCommands)GetValue(LeftWindowCommandsProperty);
			}
			set
			{
				SetValue(LeftWindowCommandsProperty, value);
			}
		}

		public WindowCommands RightWindowCommands
		{
			get
			{
				return (WindowCommands)GetValue(RightWindowCommandsProperty);
			}
			set
			{
				SetValue(RightWindowCommandsProperty, value);
			}
		}

		public WindowButtonCommands WindowButtonCommands
		{
			get
			{
				return (WindowButtonCommands)GetValue(WindowButtonCommandsProperty);
			}
			set
			{
				SetValue(WindowButtonCommandsProperty, value);
			}
		}

		public WindowCommandsOverlayBehavior LeftWindowCommandsOverlayBehavior
		{
			get
			{
				return (WindowCommandsOverlayBehavior)GetValue(LeftWindowCommandsOverlayBehaviorProperty);
			}
			set
			{
				SetValue(LeftWindowCommandsOverlayBehaviorProperty, value);
			}
		}

		public WindowCommandsOverlayBehavior RightWindowCommandsOverlayBehavior
		{
			get
			{
				return (WindowCommandsOverlayBehavior)GetValue(RightWindowCommandsOverlayBehaviorProperty);
			}
			set
			{
				SetValue(RightWindowCommandsOverlayBehaviorProperty, value);
			}
		}

		public WindowCommandsOverlayBehavior WindowButtonCommandsOverlayBehavior
		{
			get
			{
				return (WindowCommandsOverlayBehavior)GetValue(WindowButtonCommandsOverlayBehaviorProperty);
			}
			set
			{
				SetValue(WindowButtonCommandsOverlayBehaviorProperty, value);
			}
		}

		public bool IsAnyDialogOpen
		{
			get
			{
				return (bool)GetValue(IsAnyDialogOpenProperty);
			}
			private set
			{
				SetValue(IsAnyDialogOpenPropertyKey, value);
			}
		}

		public bool IgnoreTaskbarOnMaximize
		{
			get
			{
				return (bool)GetValue(IgnoreTaskbarOnMaximizeProperty);
			}
			set
			{
				SetValue(IgnoreTaskbarOnMaximizeProperty, value);
			}
		}

		public Thickness ResizeBorderThickness
		{
			get
			{
				return (Thickness)GetValue(ResizeBorderThicknessProperty);
			}
			set
			{
				SetValue(ResizeBorderThicknessProperty, value);
			}
		}

		public bool KeepBorderOnMaximize
		{
			get
			{
				return (bool)GetValue(KeepBorderOnMaximizeProperty);
			}
			set
			{
				SetValue(KeepBorderOnMaximizeProperty, value);
			}
		}

		public bool TryToBeFlickerFree
		{
			get
			{
				return (bool)GetValue(TryToBeFlickerFreeProperty);
			}
			set
			{
				SetValue(TryToBeFlickerFreeProperty, value);
			}
		}

		public SolidColorBrush OverrideDefaultWindowCommandsBrush
		{
			get
			{
				return (SolidColorBrush)GetValue(OverrideDefaultWindowCommandsBrushProperty);
			}
			set
			{
				SetValue(OverrideDefaultWindowCommandsBrushProperty, value);
			}
		}

		public bool IsMinButtonEnabled
		{
			get
			{
				return (bool)GetValue(IsMinButtonEnabledProperty);
			}
			set
			{
				SetValue(IsMinButtonEnabledProperty, value);
			}
		}

		public bool IsMaxRestoreButtonEnabled
		{
			get
			{
				return (bool)GetValue(IsMaxRestoreButtonEnabledProperty);
			}
			set
			{
				SetValue(IsMaxRestoreButtonEnabledProperty, value);
			}
		}

		public bool IsCloseButtonEnabled
		{
			get
			{
				return (bool)GetValue(IsCloseButtonEnabledProperty);
			}
			set
			{
				SetValue(IsCloseButtonEnabledProperty, value);
			}
		}

		public bool IsCloseButtonEnabledWithDialog
		{
			get
			{
				return (bool)GetValue(IsCloseButtonEnabledWithDialogProperty);
			}
			private set
			{
				SetValue(IsCloseButtonEnabledWithDialogPropertyKey, value);
			}
		}

		public bool ShowMinButton
		{
			get
			{
				return (bool)GetValue(ShowMinButtonProperty);
			}
			set
			{
				SetValue(ShowMinButtonProperty, value);
			}
		}

		public bool ShowMaxRestoreButton
		{
			get
			{
				return (bool)GetValue(ShowMaxRestoreButtonProperty);
			}
			set
			{
				SetValue(ShowMaxRestoreButtonProperty, value);
			}
		}

		public bool ShowCloseButton
		{
			get
			{
				return (bool)GetValue(ShowCloseButtonProperty);
			}
			set
			{
				SetValue(ShowCloseButtonProperty, value);
			}
		}

		public bool UseNoneWindowStyle
		{
			get
			{
				return (bool)GetValue(UseNoneWindowStyleProperty);
			}
			set
			{
				SetValue(UseNoneWindowStyleProperty, value);
			}
		}

		public bool ShowTitleBar
		{
			get
			{
				return (bool)GetValue(ShowTitleBarProperty);
			}
			set
			{
				SetValue(ShowTitleBarProperty, value);
			}
		}

		public bool ShowIconOnTitleBar
		{
			get
			{
				return (bool)GetValue(ShowIconOnTitleBarProperty);
			}
			set
			{
				SetValue(ShowIconOnTitleBarProperty, value);
			}
		}

		public WindowCommandsOverlayBehavior IconOverlayBehavior
		{
			get
			{
				return (WindowCommandsOverlayBehavior)GetValue(IconOverlayBehaviorProperty);
			}
			set
			{
				SetValue(IconOverlayBehaviorProperty, value);
			}
		}

		public bool IsWindowDraggable
		{
			get
			{
				return (bool)GetValue(IsWindowDraggableProperty);
			}
			set
			{
				SetValue(IsWindowDraggableProperty, value);
			}
		}

		public bool ShowSystemMenuOnRightClick
		{
			get
			{
				return (bool)GetValue(ShowSystemMenuOnRightClickProperty);
			}
			set
			{
				SetValue(ShowSystemMenuOnRightClickProperty, value);
			}
		}

		public bool SaveWindowPosition
		{
			get
			{
				return (bool)GetValue(SaveWindowPositionProperty);
			}
			set
			{
				SetValue(SaveWindowPositionProperty, value);
			}
		}

		public IWindowPlacementSettings WindowPlacementSettings
		{
			get
			{
				return (IWindowPlacementSettings)GetValue(WindowPlacementSettingsProperty);
			}
			set
			{
				SetValue(WindowPlacementSettingsProperty, value);
			}
		}

		public bool ShowDialogsOverTitleBar
		{
			get
			{
				return (bool)GetValue(ShowDialogsOverTitleBarProperty);
			}
			set
			{
				SetValue(ShowDialogsOverTitleBarProperty, value);
			}
		}

		public FlyoutsControl Flyouts
		{
			get
			{
				return (FlyoutsControl)GetValue(FlyoutsProperty);
			}
			set
			{
				SetValue(FlyoutsProperty, value);
			}
		}

		public MetroDialogSettings MetroDialogOptions
		{
			get
			{
				return (MetroDialogSettings)GetValue(MetroDialogOptionsProperty);
			}
			set
			{
				SetValue(MetroDialogOptionsProperty, value);
			}
		}

		public bool CloseByEscape
		{
			get
			{
				return (bool)GetValue(CloseByEscapeProperty);
			}
			set
			{
				SetValue(CloseByEscapeProperty, value);
			}
		}

		public NotificationContext NotificationContext
		{
			get
			{
				return (NotificationContext)GetValue(NotificationContextProperty);
			}
			set
			{
				SetValue(NotificationContextProperty, value);
			}
		}

		internal event EventHandler OverlayVisibilityChanged;

		public event RoutedEventHandler WindowTransitionCompleted
		{
			add
			{
				AddHandler(WindowTransitionCompletedEvent, value);
			}
			remove
			{
				RemoveHandler(WindowTransitionCompletedEvent, value);
			}
		}

		public event RoutedEventHandler FlyoutsStatusChanged
		{
			add
			{
				AddHandler(FlyoutsStatusChangedEvent, value);
			}
			remove
			{
				RemoveHandler(FlyoutsStatusChangedEvent, value);
			}
		}

		static ThemedWindow()
		{
			EnableIndeterminateProgressProperty = DependencyProperty.Register("EnableIndeterminateProgress", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(false));
			WindowTransitionsEnabledProperty = DependencyProperty.Register("WindowTransitionsEnabled", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(false));
			TitleAlignmentProperty = DependencyProperty.Register("TitleAlignment", typeof(HorizontalAlignment), typeof(ThemedWindow), new PropertyMetadata(HorizontalAlignment.Stretch, OnTitleAlignmentChanged));
			TitleCharacterCasingProperty = DependencyProperty.Register("TitleCharacterCasing", typeof(CharacterCasing), typeof(ThemedWindow), new FrameworkPropertyMetadata(CharacterCasing.Upper, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.Inherits), (object value) => CharacterCasing.Normal <= (CharacterCasing)value && (CharacterCasing)value <= CharacterCasing.Upper);
			TitleTemplateProperty = DependencyProperty.Register("TitleTemplate", typeof(DataTemplate), typeof(ThemedWindow), new PropertyMetadata(null));
			TitleBarHeightProperty = DependencyProperty.Register("TitleBarHeight", typeof(int), typeof(ThemedWindow), new PropertyMetadata(32, TitleBarHeightPropertyChangedCallback));
			WindowTitleBrushProperty = DependencyProperty.Register("WindowTitleBrush", typeof(Brush), typeof(ThemedWindow), new PropertyMetadata(Brushes.Transparent));
			TitleForegroundProperty = DependencyProperty.Register("TitleForeground", typeof(Brush), typeof(ThemedWindow));
			NonActiveBorderBrushProperty = DependencyProperty.Register("NonActiveBorderBrush", typeof(Brush), typeof(ThemedWindow), new PropertyMetadata(Brushes.Gray));
			NonActiveWindowTitleBrushProperty = DependencyProperty.Register("NonActiveWindowTitleBrush", typeof(Brush), typeof(ThemedWindow), new PropertyMetadata(Brushes.Gray));
			OverlayBrushProperty = DependencyProperty.Register("OverlayBrush", typeof(Brush), typeof(ThemedWindow), new PropertyMetadata(null));
			OverlayOpacityProperty = DependencyProperty.Register("OverlayOpacity", typeof(double), typeof(ThemedWindow), new PropertyMetadata(0.7));
			OverlayFadeInProperty = DependencyProperty.Register("OverlayFadeIn", typeof(Storyboard), typeof(ThemedWindow), new PropertyMetadata((object)null));
			OverlayFadeOutProperty = DependencyProperty.Register("OverlayFadeOut", typeof(Storyboard), typeof(ThemedWindow), new PropertyMetadata((object)null));
			LeftWindowCommandsProperty = DependencyProperty.Register("LeftWindowCommands", typeof(WindowCommands), typeof(ThemedWindow), new PropertyMetadata(null, UpdateLogicalChilds));
			RightWindowCommandsProperty = DependencyProperty.Register("RightWindowCommands", typeof(WindowCommands), typeof(ThemedWindow), new PropertyMetadata(null, UpdateLogicalChilds));
			WindowButtonCommandsProperty = DependencyProperty.Register("WindowButtonCommands", typeof(WindowButtonCommands), typeof(ThemedWindow), new PropertyMetadata(null, UpdateLogicalChilds));
			LeftWindowCommandsOverlayBehaviorProperty = DependencyProperty.Register("LeftWindowCommandsOverlayBehavior", typeof(WindowCommandsOverlayBehavior), typeof(ThemedWindow), new PropertyMetadata(WindowCommandsOverlayBehavior.Flyouts, OnShowTitleBarPropertyChangedCallback));
			RightWindowCommandsOverlayBehaviorProperty = DependencyProperty.Register("RightWindowCommandsOverlayBehavior", typeof(WindowCommandsOverlayBehavior), typeof(ThemedWindow), new PropertyMetadata(WindowCommandsOverlayBehavior.Flyouts, OnShowTitleBarPropertyChangedCallback));
			WindowButtonCommandsOverlayBehaviorProperty = DependencyProperty.Register("WindowButtonCommandsOverlayBehavior", typeof(WindowCommandsOverlayBehavior), typeof(ThemedWindow), new PropertyMetadata(WindowCommandsOverlayBehavior.Always, OnShowTitleBarPropertyChangedCallback));
			IsAnyDialogOpenPropertyKey = DependencyProperty.RegisterReadOnly("IsAnyDialogOpen", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(false));
			IsAnyDialogOpenProperty = IsAnyDialogOpenPropertyKey.DependencyProperty;
			IgnoreTaskbarOnMaximizeProperty = DependencyProperty.Register("IgnoreTaskbarOnMaximize", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(false));
			ResizeBorderThicknessProperty = DependencyProperty.Register("ResizeBorderThickness", typeof(Thickness), typeof(ThemedWindow), new PropertyMetadata(new Thickness(6.0)));
			KeepBorderOnMaximizeProperty = DependencyProperty.Register("KeepBorderOnMaximize", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(true));
			TryToBeFlickerFreeProperty = DependencyProperty.Register("TryToBeFlickerFree", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(true));
			OverrideDefaultWindowCommandsBrushProperty = DependencyProperty.Register("OverrideDefaultWindowCommandsBrush", typeof(SolidColorBrush), typeof(ThemedWindow));
			IsMinButtonEnabledProperty = DependencyProperty.Register("IsMinButtonEnabled", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(true));
			IsMaxRestoreButtonEnabledProperty = DependencyProperty.Register("IsMaxRestoreButtonEnabled", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(true));
			IsCloseButtonEnabledProperty = DependencyProperty.Register("IsCloseButtonEnabled", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(true));
			IsCloseButtonEnabledWithDialogPropertyKey = DependencyProperty.RegisterReadOnly("IsCloseButtonEnabledWithDialog", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(true));
			IsCloseButtonEnabledWithDialogProperty = IsCloseButtonEnabledWithDialogPropertyKey.DependencyProperty;
			ShowMinButtonProperty = DependencyProperty.Register("ShowMinButton", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(true));
			ShowMaxRestoreButtonProperty = DependencyProperty.Register("ShowMaxRestoreButton", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(true));
			ShowCloseButtonProperty = DependencyProperty.Register("ShowCloseButton", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(true));
			UseNoneWindowStyleProperty = DependencyProperty.Register("UseNoneWindowStyle", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(false, OnUseNoneWindowStylePropertyChangedCallback));
			ShowTitleBarProperty = DependencyProperty.Register("ShowTitleBar", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(true, OnShowTitleBarPropertyChangedCallback, OnShowTitleBarCoerceValueCallback));
			ShowIconOnTitleBarProperty = DependencyProperty.Register("ShowIconOnTitleBar", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(true, OnShowIconOnTitleBarPropertyChangedCallback));
			IconOverlayBehaviorProperty = DependencyProperty.Register("IconOverlayBehavior", typeof(WindowCommandsOverlayBehavior), typeof(ThemedWindow), new PropertyMetadata(WindowCommandsOverlayBehavior.Never, OnShowTitleBarPropertyChangedCallback));
			IsWindowDraggableProperty = DependencyProperty.Register("IsWindowDraggable", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(true));
			ShowSystemMenuOnRightClickProperty = DependencyProperty.Register("ShowSystemMenuOnRightClick", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(true));
			WindowTransitionCompletedEvent = EventManager.RegisterRoutedEvent("WindowTransitionCompleted", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(ThemedWindow));
			SaveWindowPositionProperty = DependencyProperty.Register("SaveWindowPosition", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(false));
			WindowPlacementSettingsProperty = DependencyProperty.Register("WindowPlacementSettings", typeof(IWindowPlacementSettings), typeof(ThemedWindow), new PropertyMetadata(null));
			ShowDialogsOverTitleBarProperty = DependencyProperty.Register("ShowDialogsOverTitleBar", typeof(bool), typeof(ThemedWindow), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));
			FlyoutsStatusChangedEvent = EventManager.RegisterRoutedEvent("FlyoutsStatusChanged", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(ThemedWindow));
			FlyoutsProperty = DependencyProperty.Register("Flyouts", typeof(FlyoutsControl), typeof(ThemedWindow), new PropertyMetadata(null, UpdateLogicalChilds));
			MetroDialogOptionsProperty = DependencyProperty.Register("MetroDialogOptions", typeof(MetroDialogSettings), typeof(ThemedWindow), new PropertyMetadata((object)null));
			CloseByEscapeProperty = DependencyProperty.Register("CloseByEscape", typeof(bool), typeof(ThemedWindow), new PropertyMetadata(false));
			NotificationContextProperty = DependencyProperty.Register("NotificationContext", typeof(NotificationContext), typeof(ThemedWindow), new PropertyMetadata((object)null));
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ThemedWindow), new FrameworkPropertyMetadata(typeof(ThemedWindow)));
		}

		public ThemedWindow()
		{
			SetCurrentValue(MetroDialogOptionsProperty, new MetroDialogSettings());
			base.DataContextChanged += ThemedWindow_DataContextChanged;
			base.Loaded += ThemedWindow_Loaded;
			base.Initialized += OnInitialized;
			base.SourceInitialized += OnSourceInitialized;
			InitializeBehaviors();
			base.WindowStartupLocation = WindowStartupLocation.CenterScreen;
			base.KeyDown += ThemedWindow_KeyDown;
			NotificationContext = new NotificationContext(this);
			base.Closing += delegate
			{
				try
				{
					if (base.Owner != null)
					{
						base.Owner.Activate();
					}
					else
					{
						WindowInteropHelper windowInteropHelper = new WindowInteropHelper(this);
						if (windowInteropHelper.Owner.ToInt32() > 0)
						{
							SetForegroundWindowNative(windowInteropHelper.Owner);
						}
					}
				}
				catch
				{
				}
			};
			base.SizeChanged += OnSizeChanged;
			Uri bitmapUri = new Uri("pack://application:,,,/WpfThemes;component/app.ico");
			base.Icon = BitmapFrame.Create(bitmapUri);
		}

		private void OnInitialized(object sender, EventArgs e)
		{
			try
			{
				SetLanguageProvider();
				SetThemeForWindow(IsConfiguratorOpen() ? "ConfiguratorStyle" : "PluginStyle");
			}
			catch (Exception)
			{
			}
		}

		private void OnSourceInitialized(object sender, EventArgs e)
		{
			try
			{
				IntPtr handle = new WindowInteropHelper(this).Handle;
				HwndSource hwndSource = HwndSource.FromHwnd(handle);
				if (hwndSource != null)
				{
					hwndSource.AddHook(WindowProc);
				}
			}
			catch (Exception)
			{
			}
		}

		private void OnSizeChanged(object sender, SizeChangedEventArgs e)
		{
			if (_lastWindowState != base.WindowState)
			{
				_lastWindowState = base.WindowState;
				if (base.WindowState == WindowState.Maximized)
				{
					_border.CornerRadius = new CornerRadius(0.0);
					_flyoutModal.RadiusX = 0.0;
					_flyoutModal.RadiusY = 0.0;
				}
				else
				{
					_border.CornerRadius = new CornerRadius(8.0);
					_flyoutModal.RadiusX = 8.0;
					_flyoutModal.RadiusY = 8.0;
				}
			}
		}

		private IntPtr WindowProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			if (msg == 36)
			{
				ThemedWindowNative.WmGetMinMaxInfo(hwnd, lParam, (int)base.MinWidth, (int)base.MinHeight);
				handled = true;
			}
			return (IntPtr)0;
		}

		[DllImport("User32.dll", EntryPoint = "SetForegroundWindow")]
		private static extern IntPtr SetForegroundWindowNative(IntPtr hWnd);

		private void ThemedWindow_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key != Key.Escape)
			{
				return;
			}
			bool closeByEscape = CloseByEscape;
			bool result;
			bool flag = !bool.TryParse(RegistryHelpers.GetValue("CloseWindowsByEsc"), out result) || result;
			bool flag2 = flag;
			if (flag && !closeByEscape)
			{
				flag2 = false;
			}
			if (flag2)
			{
				if (IsModal())
				{
					base.DialogResult = false;
				}
				try
				{
					Close();
				}
				catch
				{
				}
			}
		}

		private bool IsModal()
		{
			FieldInfo field = typeof(Window).GetField("_showingAsDialog", BindingFlags.Instance | BindingFlags.NonPublic);
			return field != null && (bool)field.GetValue(this);
		}

		private static bool IsConfiguratorOpen()
		{
			int sessionId = Process.GetCurrentProcess().SessionId;
			return Process.GetProcessesByName("mpConfig").Any((Process p) => p.SessionId == sessionId);
		}

		private void SetThemeForWindow(string regKeyName)
		{
			string themeFromSettings = RegistryHelpers.GetValue(regKeyName);
			WpfThemes.Theme theme = ThemeManager.Themes.FirstOrDefault((WpfThemes.Theme t) => t.Name == themeFromSettings);
			ThemeManager.ChangeTheme(base.Resources, theme ?? ThemeManager.Themes.Single((WpfThemes.Theme t) => t.Name == "LightBlue"), false);
		}

		private void SetLanguageProvider()
		{
			XmlDataProvider xmlDataProvider = TryFindResource("Lang") as XmlDataProvider;
			if (xmlDataProvider != null)
			{
				UpdateLanguageProvider(xmlDataProvider);
			}
			XmlDataProvider xmlDataProvider2 = TryFindResource("LangCommon") as XmlDataProvider;
			if (xmlDataProvider2 != null)
			{
				UpdateLanguageProvider(xmlDataProvider2);
			}
		}

		private void UpdateLanguageProvider(XmlDataProvider xmlDataProvider)
		{
			xmlDataProvider.Source = null;
			xmlDataProvider.Document = LanguageStorage.GetLanguageDocument(xmlDataProvider.XPath);
		}

		private static void OnTitleAlignmentChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
		{
			ThemedWindow themedWindow = dependencyObject as ThemedWindow;
			if (themedWindow != null)
			{
				themedWindow.SizeChanged -= themedWindow.ThemedWindow_SizeChanged;
				if (e.NewValue is HorizontalAlignment && (HorizontalAlignment)e.NewValue == HorizontalAlignment.Center)
				{
					themedWindow.SizeChanged += themedWindow.ThemedWindow_SizeChanged;
				}
			}
		}

		private static void TitleBarHeightPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
		{
			ThemedWindow themedWindow = (ThemedWindow)dependencyObject;
			if (e.NewValue != e.OldValue)
			{
				themedWindow.SetVisibilityForAllTitleElements();
			}
		}

		private static void OnShowTitleBarPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ThemedWindow themedWindow = (ThemedWindow)d;
			if (e.NewValue != e.OldValue)
			{
				themedWindow.SetVisibilityForAllTitleElements();
			}
		}

		private static void OnUseNoneWindowStylePropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.NewValue != e.OldValue && (bool)e.NewValue)
			{
				((ThemedWindow)d).SetCurrentValue(ShowTitleBarProperty, false);
			}
		}

		private static object OnShowTitleBarCoerceValueCallback(DependencyObject d, object value)
		{
			if (((ThemedWindow)d).UseNoneWindowStyle)
			{
				return false;
			}
			return value;
		}

		private static void OnShowIconOnTitleBarPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ThemedWindow themedWindow = (ThemedWindow)d;
			if (e.NewValue != e.OldValue)
			{
				themedWindow.SetVisibilityForIcon();
			}
		}

		private void InitializeBehaviors()
		{
			WindowsSettingBehaviour value = new WindowsSettingBehaviour();
			StylizedBehaviorCollection value2 = new StylizedBehaviorCollection { (Behavior)(object)value };
			StylizedBehaviors.SetBehaviors(this, value2);
		}

		private void ThemedWindow_Loaded(object sender, RoutedEventArgs e)
		{
			_lastWindowState = base.WindowState;
			if (Flyouts == null)
			{
				Flyouts = new FlyoutsControl();
			}
			ThemeManager.IsThemeChanged += ThemeManagerOnIsThemeChanged;
			base.Unloaded += delegate
			{
				ThemeManager.IsThemeChanged -= ThemeManagerOnIsThemeChanged;
			};
			_notificationGrid = GetTemplateChild("PART_NotificationGrid") as Grid;
			SetNotificationGridVisibility();
			NewYearDecoration();
		}

		private async void SetNotificationGridVisibility()
		{
			await Task.Delay(250);
			if (_notificationGrid != null)
			{
				_notificationGrid.Visibility = Visibility.Visible;
			}
		}

		private static void UpdateLogicalChilds(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
		{
			ThemedWindow themedWindow = dependencyObject as ThemedWindow;
			if (themedWindow != null)
			{
				FrameworkElement frameworkElement = e.OldValue as FrameworkElement;
				if (frameworkElement != null)
				{
					themedWindow.RemoveLogicalChild(frameworkElement);
				}
				FrameworkElement frameworkElement2 = e.NewValue as FrameworkElement;
				if (frameworkElement2 != null)
				{
					themedWindow.AddLogicalChild(frameworkElement2);
					frameworkElement2.DataContext = themedWindow.DataContext;
				}
			}
		}

		public override void OnApplyTemplate()
		{
			base.OnApplyTemplate();
			LeftWindowCommandsPresenter = GetTemplateChild("PART_LeftWindowCommands") as ContentPresenter;
			RightWindowCommandsPresenter = GetTemplateChild("PART_RightWindowCommands") as ContentPresenter;
			WindowButtonCommandsPresenter = GetTemplateChild("PART_WindowButtonCommands") as ContentPresenter;
			if (LeftWindowCommands == null)
			{
				LeftWindowCommands = new WindowCommands();
			}
			if (RightWindowCommands == null)
			{
				RightWindowCommands = new WindowCommands();
			}
			if (WindowButtonCommands == null)
			{
				WindowButtonCommands = new WindowButtonCommands();
			}
			LeftWindowCommands.ParentWindow = this;
			RightWindowCommands.ParentWindow = this;
			WindowButtonCommands.ParentWindow = this;
			OverlayBox = GetTemplateChild("PART_OverlayBox") as Border;
			ActiveDialogContainer = GetTemplateChild("PART_ActiveDialogContainer") as Grid;
			InactiveDialogContainer = GetTemplateChild("PART_InactiveDialogsContainer") as Grid;
			_flyoutModal = (Rectangle)GetTemplateChild("PART_FlyoutModal");
			_flyoutModal.PreviewMouseDown += FlyoutsPreviewMouseDown;
			base.PreviewMouseDown += FlyoutsPreviewMouseDown;
			_icon = GetTemplateChild("PART_Icon") as FrameworkElement;
			_logoIcon = GetTemplateChild("PART_Icon") as Rectangle;
			_titleBar = GetTemplateChild("PART_TitleBar") as UIElement;
			_titleBarBackground = GetTemplateChild("PART_WindowTitleBackground") as UIElement;
			_windowTitleThumb = GetTemplateChild("PART_WindowTitleThumb") as Thumb;
			_flyoutModalDragMoveThumb = GetTemplateChild("PART_FlyoutModalDragMoveThumb") as Thumb;
			_border = GetTemplateChild("PART_Border") as Border;
			SetVisibilityForAllTitleElements();
			MetroContentControl metroContentControl = GetTemplateChild("PART_Content") as MetroContentControl;
			if (metroContentControl != null)
			{
				metroContentControl.TransitionCompleted += delegate
				{
					RaiseEvent(new RoutedEventArgs(WindowTransitionCompletedEvent));
				};
			}
			_initBorderBrush = _border.BorderBrush;
		}

		protected override async void OnClosing(CancelEventArgs e)
		{
			if (!e.Cancel)
			{
				BaseDialog dialog = await this.GetCurrentDialogAsync<BaseDialog>();
				e.Cancel = dialog != null && (ShowDialogsOverTitleBar || dialog.DialogSettings == null || !dialog.DialogSettings.OwnerCanCloseWithDialog);
			}
			base.OnClosing(e);
		}

		private void ThemedWindow_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			if (LeftWindowCommands != null)
			{
				LeftWindowCommands.DataContext = base.DataContext;
			}
			if (RightWindowCommands != null)
			{
				RightWindowCommands.DataContext = base.DataContext;
			}
			if (WindowButtonCommands != null)
			{
				WindowButtonCommands.DataContext = base.DataContext;
			}
			if (Flyouts != null)
			{
				Flyouts.DataContext = base.DataContext;
			}
		}

		private void ThemeManagerOnIsThemeChanged(object sender, OnThemeChangedEventArgs e)
		{
			if (e.Theme == null)
			{
				return;
			}
			try
			{
				List<Flyout> list = Flyouts.GetFlyouts().ToList();
				List<FlyoutsControl> source = (base.Content as DependencyObject).FindChildren<FlyoutsControl>(true).ToList();
				if (source.Any())
				{
					list.AddRange(source.SelectMany((FlyoutsControl flyoutsControl) => flyoutsControl.GetFlyouts()));
				}
			}
			catch
			{
			}
			ButtonAssist.ClearInitLists();
			NewYearDecoration();
		}

		private void FlyoutsPreviewMouseDown(object sender, MouseButtonEventArgs e)
		{
			DependencyObject dependencyObject = e.OriginalSource as DependencyObject;
			if (dependencyObject != null && (dependencyObject.TryFindParent<Flyout>() != null || object.Equals(dependencyObject, OverlayBox) || dependencyObject.TryFindParent<BaseDialog>() != null || object.Equals(dependencyObject.TryFindParent<ContentControl>(), _icon) || object.Equals(dependencyObject.TryFindParent<Rectangle>(), _logoIcon) || dependencyObject.TryFindParent<WindowCommands>() != null || dependencyObject.TryFindParent<WindowButtonCommands>() != null))
			{
				return;
			}
			if (!Flyouts.OverrideExternalCloseButton.HasValue)
			{
				foreach (Flyout item in from x in Flyouts.GetFlyouts()
					where x.IsOpen && x.ExternalCloseButton == e.ChangedButton && (!x.IsPinned || Flyouts.OverrideIsPinned)
					select x)
				{
					item.IsOpen = false;
				}
				return;
			}
			if (Flyouts.OverrideExternalCloseButton != e.ChangedButton)
			{
				return;
			}
			foreach (Flyout item2 in from x in Flyouts.GetFlyouts()
				where x.IsOpen && (!x.IsPinned || Flyouts.OverrideIsPinned)
				select x)
			{
				item2.IsOpen = false;
			}
		}

		private void ThemedWindow_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			if (TitleAlignment == HorizontalAlignment.Center)
			{
				double num = base.ActualWidth / 2.0;
				double num2 = _titleBar.DesiredSize.Width / 2.0;
				double num3 = _logoIcon.ActualWidth + LeftWindowCommands.ActualWidth;
				double num4 = WindowButtonCommands.ActualWidth + RightWindowCommands.ActualWidth;
				double num5 = num3 + num2 + 5.0;
				double num6 = num4 + num2 + 5.0;
				if (num5 < num && num6 < num)
				{
					Grid.SetColumn(_titleBar, 0);
					Grid.SetColumnSpan(_titleBar, 7);
				}
				else
				{
					Grid.SetColumn(_titleBar, 3);
					Grid.SetColumnSpan(_titleBar, 1);
				}
			}
		}

		private void SetVisibilityForIcon()
		{
			if (_icon != null)
			{
				Visibility visibility = (((!IconOverlayBehavior.HasFlag(WindowCommandsOverlayBehavior.HiddenTitleBar) || ShowTitleBar) && (!ShowIconOnTitleBar || !ShowTitleBar)) ? Visibility.Collapsed : Visibility.Visible);
				_icon.Visibility = visibility;
			}
			if (_logoIcon != null)
			{
				Visibility visibility2 = (((!IconOverlayBehavior.HasFlag(WindowCommandsOverlayBehavior.HiddenTitleBar) || ShowTitleBar) && (!ShowIconOnTitleBar || !ShowTitleBar)) ? Visibility.Collapsed : Visibility.Visible);
				_logoIcon.Visibility = visibility2;
			}
		}

		private void SetVisibilityForAllTitleElements()
		{
			SetVisibilityForIcon();
			Visibility visibility = ((TitleBarHeight <= 0 || !ShowTitleBar || UseNoneWindowStyle) ? Visibility.Collapsed : Visibility.Visible);
			UIElement titleBar = _titleBar;
			if (titleBar != null)
			{
				titleBar.SetCurrentValue(UIElement.VisibilityProperty, visibility);
			}
			UIElement titleBarBackground = _titleBarBackground;
			if (titleBarBackground != null)
			{
				titleBarBackground.SetCurrentValue(UIElement.VisibilityProperty, visibility);
			}
			Visibility visibility2 = ((!LeftWindowCommandsOverlayBehavior.HasFlag(WindowCommandsOverlayBehavior.HiddenTitleBar) || UseNoneWindowStyle) ? visibility : Visibility.Visible);
			ContentPresenter leftWindowCommandsPresenter = LeftWindowCommandsPresenter;
			if (leftWindowCommandsPresenter != null)
			{
				leftWindowCommandsPresenter.SetCurrentValue(UIElement.VisibilityProperty, visibility2);
			}
			Visibility visibility3 = ((!RightWindowCommandsOverlayBehavior.HasFlag(WindowCommandsOverlayBehavior.HiddenTitleBar) || UseNoneWindowStyle) ? visibility : Visibility.Visible);
			ContentPresenter rightWindowCommandsPresenter = RightWindowCommandsPresenter;
			if (rightWindowCommandsPresenter != null)
			{
				rightWindowCommandsPresenter.SetCurrentValue(UIElement.VisibilityProperty, visibility3);
			}
			Visibility visibility4 = ((!WindowButtonCommandsOverlayBehavior.HasFlag(WindowCommandsOverlayBehavior.HiddenTitleBar)) ? visibility : Visibility.Visible);
			ContentPresenter windowButtonCommandsPresenter = WindowButtonCommandsPresenter;
			if (windowButtonCommandsPresenter != null)
			{
				windowButtonCommandsPresenter.SetCurrentValue(UIElement.VisibilityProperty, visibility4);
			}
			SetWindowEvents();
		}

		private void ClearWindowEvents()
		{
			if (_windowTitleThumb != null)
			{
				_windowTitleThumb.PreviewMouseLeftButtonUp -= WindowTitleThumbOnPreviewMouseLeftButtonUp;
				_windowTitleThumb.DragDelta -= WindowTitleThumbMoveOnDragDelta;
				_windowTitleThumb.MouseDoubleClick -= WindowTitleThumbChangeWindowStateOnMouseDoubleClick;
				_windowTitleThumb.MouseRightButtonUp -= WindowTitleThumbSystemMenuOnMouseRightButtonUp;
			}
			IMetroThumb metroThumb = _titleBar as IMetroThumb;
			if (metroThumb != null)
			{
				metroThumb.PreviewMouseLeftButtonUp -= WindowTitleThumbOnPreviewMouseLeftButtonUp;
				metroThumb.DragDelta -= WindowTitleThumbMoveOnDragDelta;
				metroThumb.MouseDoubleClick -= WindowTitleThumbChangeWindowStateOnMouseDoubleClick;
				metroThumb.MouseRightButtonUp -= WindowTitleThumbSystemMenuOnMouseRightButtonUp;
			}
			if (_flyoutModalDragMoveThumb != null)
			{
				_flyoutModalDragMoveThumb.PreviewMouseLeftButtonUp -= WindowTitleThumbOnPreviewMouseLeftButtonUp;
				_flyoutModalDragMoveThumb.DragDelta -= WindowTitleThumbMoveOnDragDelta;
				_flyoutModalDragMoveThumb.MouseDoubleClick -= WindowTitleThumbChangeWindowStateOnMouseDoubleClick;
				_flyoutModalDragMoveThumb.MouseRightButtonUp -= WindowTitleThumbSystemMenuOnMouseRightButtonUp;
			}
			if (_icon != null)
			{
				_icon.MouseDown -= IconMouseDown;
			}
			if (_logoIcon != null)
			{
				_logoIcon.MouseDown -= IconMouseDown;
			}
			base.SizeChanged -= ThemedWindow_SizeChanged;
		}

		private void SetWindowEvents()
		{
			ClearWindowEvents();
			if (_icon != null && _icon.Visibility == Visibility.Visible)
			{
				_icon.MouseDown += IconMouseDown;
			}
			if (_logoIcon != null && _logoIcon.Visibility == Visibility.Visible)
			{
				_logoIcon.MouseDown += IconMouseDown;
			}
			if (_windowTitleThumb != null)
			{
				_windowTitleThumb.PreviewMouseLeftButtonUp += WindowTitleThumbOnPreviewMouseLeftButtonUp;
				_windowTitleThumb.DragDelta += WindowTitleThumbMoveOnDragDelta;
				_windowTitleThumb.MouseDoubleClick += WindowTitleThumbChangeWindowStateOnMouseDoubleClick;
				_windowTitleThumb.MouseRightButtonUp += WindowTitleThumbSystemMenuOnMouseRightButtonUp;
			}
			IMetroThumb metroThumb = _titleBar as IMetroThumb;
			if (metroThumb != null)
			{
				metroThumb.PreviewMouseLeftButtonUp += WindowTitleThumbOnPreviewMouseLeftButtonUp;
				metroThumb.DragDelta += WindowTitleThumbMoveOnDragDelta;
				metroThumb.MouseDoubleClick += WindowTitleThumbChangeWindowStateOnMouseDoubleClick;
				metroThumb.MouseRightButtonUp += WindowTitleThumbSystemMenuOnMouseRightButtonUp;
			}
			if (_flyoutModalDragMoveThumb != null)
			{
				_flyoutModalDragMoveThumb.PreviewMouseLeftButtonUp += WindowTitleThumbOnPreviewMouseLeftButtonUp;
				_flyoutModalDragMoveThumb.DragDelta += WindowTitleThumbMoveOnDragDelta;
				_flyoutModalDragMoveThumb.MouseDoubleClick += WindowTitleThumbChangeWindowStateOnMouseDoubleClick;
				_flyoutModalDragMoveThumb.MouseRightButtonUp += WindowTitleThumbSystemMenuOnMouseRightButtonUp;
			}
			if (_titleBar != null && TitleAlignment == HorizontalAlignment.Center)
			{
				base.SizeChanged += ThemedWindow_SizeChanged;
			}
		}

		private void IconMouseDown(object sender, MouseButtonEventArgs e)
		{
			if (e.ChangedButton == MouseButton.Left)
			{
				if (e.ClickCount == 2)
				{
					Close();
				}
				else
				{
					ShowSystemMenuPhysicalCoordinates(this, PointToScreen(new Point(0.0, TitleBarHeight)));
				}
			}
		}

		private void WindowTitleThumbOnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			DoWindowTitleThumbOnPreviewMouseLeftButtonUp(this, e);
		}

		private void WindowTitleThumbMoveOnDragDelta(object sender, DragDeltaEventArgs dragDeltaEventArgs)
		{
			DoWindowTitleThumbMoveOnDragDelta(sender as IMetroThumb, this, dragDeltaEventArgs);
		}

		private void WindowTitleThumbChangeWindowStateOnMouseDoubleClick(object sender, MouseButtonEventArgs mouseButtonEventArgs)
		{
			DoWindowTitleThumbChangeWindowStateOnMouseDoubleClick(this, mouseButtonEventArgs);
		}

		private void WindowTitleThumbSystemMenuOnMouseRightButtonUp(object sender, MouseButtonEventArgs e)
		{
			DoWindowTitleThumbSystemMenuOnMouseRightButtonUp(this, e);
		}

		internal static void DoWindowTitleThumbOnPreviewMouseLeftButtonUp(ThemedWindow window, MouseButtonEventArgs mouseButtonEventArgs)
		{
			if (mouseButtonEventArgs.Source == mouseButtonEventArgs.OriginalSource)
			{
				Mouse.Capture(null);
			}
		}

		private static void ShowSystemMenuPhysicalCoordinates(Window window, Point physicalScreenLocation)
		{
			if (window == null)
			{
				return;
			}
			IntPtr handle = new WindowInteropHelper(window).Handle;
			if (!(handle == IntPtr.Zero) && NativeMethods.IsWindow(handle))
			{
				IntPtr systemMenu = NativeMethods.GetSystemMenu(handle, false);
				uint num = NativeMethods.TrackPopupMenuEx(systemMenu, 256u, (int)physicalScreenLocation.X, (int)physicalScreenLocation.Y, handle, IntPtr.Zero);
				if (num != 0)
				{
					NativeMethods.PostMessage(handle, WM.SYSCOMMAND, new IntPtr(num), IntPtr.Zero);
				}
			}
		}

		internal static void DoWindowTitleThumbMoveOnDragDelta(IMetroThumb thumb, ThemedWindow window, DragDeltaEventArgs dragDeltaEventArgs)
		{
			if (thumb == null)
			{
				throw new ArgumentNullException("thumb");
			}
			if (window == null)
			{
				throw new ArgumentNullException("window");
			}
			if (!window.IsWindowDraggable || (!(Math.Abs(dragDeltaEventArgs.HorizontalChange) > 2.0) && !(Math.Abs(dragDeltaEventArgs.VerticalChange) > 2.0)))
			{
				return;
			}
			window.VerifyAccess();
			bool flag = window.WindowState == WindowState.Maximized;
			bool flag2 = Mouse.GetPosition(thumb).Y <= (double)window.TitleBarHeight && window.TitleBarHeight > 0;
			if (!flag2 && flag)
			{
				return;
			}
			UnsafeNativeMethods.ReleaseCapture();
			if (flag)
			{
				EventHandler windowOnStateChanged = null;
				windowOnStateChanged = delegate
				{
					window.StateChanged -= windowOnStateChanged;
					if (window.WindowState == WindowState.Normal)
					{
						Mouse.Capture(thumb, CaptureMode.Element);
					}
				};
				window.StateChanged += windowOnStateChanged;
			}
			IntPtr criticalHandle = window.CriticalHandle;
			NativeMethods.SendMessage(criticalHandle, WM.SYSCOMMAND, (IntPtr)61458, IntPtr.Zero);
			NativeMethods.SendMessage(criticalHandle, WM.LBUTTONUP, IntPtr.Zero, IntPtr.Zero);
		}

		internal static void DoWindowTitleThumbChangeWindowStateOnMouseDoubleClick(ThemedWindow window, MouseButtonEventArgs mouseButtonEventArgs)
		{
			if (mouseButtonEventArgs.ChangedButton != 0)
			{
				return;
			}
			bool flag = window.ResizeMode == ResizeMode.CanResizeWithGrip || window.ResizeMode == ResizeMode.CanResize;
			bool flag2 = Mouse.GetPosition(window).Y <= (double)window.TitleBarHeight && window.TitleBarHeight > 0;
			if (flag && flag2)
			{
				if (window.WindowState == WindowState.Normal)
				{
					ControlzEx.Windows.Shell.SystemCommands.MaximizeWindow(window);
				}
				else
				{
					ControlzEx.Windows.Shell.SystemCommands.RestoreWindow(window);
				}
				mouseButtonEventArgs.Handled = true;
			}
		}

		internal static void DoWindowTitleThumbSystemMenuOnMouseRightButtonUp(ThemedWindow window, MouseButtonEventArgs e)
		{
			if (window.ShowSystemMenuOnRightClick)
			{
				Point position = e.GetPosition(window);
				if ((position.Y <= (double)window.TitleBarHeight && window.TitleBarHeight > 0) || (window.UseNoneWindowStyle && window.TitleBarHeight <= 0))
				{
					ShowSystemMenuPhysicalCoordinates(window, window.PointToScreen(position));
				}
			}
		}

		internal T GetPart<T>(string name) where T : class
		{
			return GetTemplateChild(name) as T;
		}

		internal DependencyObject GetPart(string name)
		{
			return GetTemplateChild(name);
		}

		internal void HandleFlyoutStatusChange(Flyout flyout, IList<Flyout> visibleFlyouts)
		{
			int num = (flyout.IsOpen ? (Panel.GetZIndex(flyout) + 3) : (visibleFlyouts.Count() + 2));
			FrameworkElement icon = _icon;
			if (icon != null)
			{
				icon.SetValue(Panel.ZIndexProperty, (!flyout.IsModal || !flyout.IsOpen) ? ((!IconOverlayBehavior.HasFlag(WindowCommandsOverlayBehavior.Flyouts)) ? 1 : num) : 0);
			}
			Rectangle logoIcon = _logoIcon;
			if (logoIcon != null)
			{
				logoIcon.SetValue(Panel.ZIndexProperty, (!flyout.IsModal || !flyout.IsOpen) ? ((!IconOverlayBehavior.HasFlag(WindowCommandsOverlayBehavior.Flyouts)) ? 1 : num) : 0);
			}
			ContentPresenter leftWindowCommandsPresenter = LeftWindowCommandsPresenter;
			if (leftWindowCommandsPresenter != null)
			{
				leftWindowCommandsPresenter.SetValue(Panel.ZIndexProperty, (!flyout.IsModal || !flyout.IsOpen) ? ((!LeftWindowCommandsOverlayBehavior.HasFlag(WindowCommandsOverlayBehavior.Flyouts)) ? 1 : num) : 0);
			}
			ContentPresenter rightWindowCommandsPresenter = RightWindowCommandsPresenter;
			if (rightWindowCommandsPresenter != null)
			{
				rightWindowCommandsPresenter.SetValue(Panel.ZIndexProperty, (!flyout.IsModal || !flyout.IsOpen) ? ((!RightWindowCommandsOverlayBehavior.HasFlag(WindowCommandsOverlayBehavior.Flyouts)) ? 1 : num) : 0);
			}
			ContentPresenter windowButtonCommandsPresenter = WindowButtonCommandsPresenter;
			if (windowButtonCommandsPresenter != null)
			{
				windowButtonCommandsPresenter.SetValue(Panel.ZIndexProperty, (!flyout.IsModal || !flyout.IsOpen) ? ((!WindowButtonCommandsOverlayBehavior.HasFlag(WindowCommandsOverlayBehavior.Flyouts)) ? 1 : num) : 0);
			}
			if (_flyoutModal != null)
			{
				_flyoutModal.Visibility = ((!visibleFlyouts.Any((Flyout x) => x.IsModal)) ? Visibility.Hidden : Visibility.Visible);
				if (_flyoutModal.Visibility == Visibility.Visible)
				{
					_border.BorderBrush = Brushes.Transparent;
				}
				else
				{
					_border.BorderBrush = _initBorderBrush;
				}
			}
			RaiseEvent(new FlyoutStatusChangedRoutedEventArgs(FlyoutsStatusChangedEvent, this)
			{
				ChangedFlyout = flyout
			});
		}

		public void StoreFocus(IInputElement thisElement = null)
		{
			base.Dispatcher.BeginInvoke((Action)delegate
			{
				_restoreFocus = thisElement ?? _restoreFocus ?? FocusManager.GetFocusedElement(this);
			});
		}

		internal void RestoreFocus()
		{
			if (_restoreFocus != null)
			{
				base.Dispatcher.BeginInvoke((Action)delegate
				{
					Keyboard.Focus(_restoreFocus);
					_restoreFocus = null;
				});
			}
		}

		public void ResetStoredFocus()
		{
			_restoreFocus = null;
		}

		private bool CanUseOverlayFadingStoryboard(Storyboard sb, out DoubleAnimation animation)
		{
			animation = null;
			if (sb == null)
			{
				return false;
			}
			sb.Dispatcher.VerifyAccess();
			animation = sb.Children.OfType<DoubleAnimation>().FirstOrDefault();
			if (animation == null)
			{
				return false;
			}
			return (sb.Duration.HasTimeSpan && sb.Duration.TimeSpan.Ticks > 0) || sb.AccelerationRatio > 0.0 || sb.DecelerationRatio > 0.0 || (animation.Duration.HasTimeSpan && animation.Duration.TimeSpan.Ticks > 0) || animation.AccelerationRatio > 0.0 || animation.DecelerationRatio > 0.0;
		}

		public Task ShowOverlayAsync()
		{
			if (OverlayBox == null)
			{
				throw new InvalidOperationException("OverlayBox can not be founded in this ThemedWindow's template. Are you calling this before the window has loaded?");
			}
			TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
			if (IsOverlayVisible() && _overlayStoryboard == null)
			{
				tcs.SetResult(null);
				return tcs.Task;
			}
			base.Dispatcher.VerifyAccess();
			Storyboard overlayFadeIn = OverlayFadeIn;
			Storyboard sb = ((overlayFadeIn != null) ? overlayFadeIn.Clone() : null);
			_overlayStoryboard = sb;
			DoubleAnimation animation;
			if (CanUseOverlayFadingStoryboard(sb, out animation))
			{
				OverlayBox.SetCurrentValue(UIElement.VisibilityProperty, Visibility.Visible);
				animation.To = OverlayOpacity;
				EventHandler completionHandler = null;
				completionHandler = delegate
				{
					sb.Completed -= completionHandler;
					if (_overlayStoryboard == sb)
					{
						_overlayStoryboard = null;
					}
					tcs.TrySetResult(null);
				};
				sb.Completed += completionHandler;
				OverlayBox.BeginStoryboard(sb);
			}
			else
			{
				ShowOverlay();
				tcs.TrySetResult(null);
			}
			_border.BorderBrush = Brushes.Transparent;
			EventHandler overlayVisibilityChanged = this.OverlayVisibilityChanged;
			if (overlayVisibilityChanged != null)
			{
				overlayVisibilityChanged(this, EventArgs.Empty);
			}
			return tcs.Task;
		}

		public Task HideOverlayAsync()
		{
			if (OverlayBox == null)
			{
				throw new InvalidOperationException("OverlayBox can not be founded in this ThemedWindow's template. Are you calling this before the window has loaded?");
			}
			TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
			if (OverlayBox.Visibility == Visibility.Visible && OverlayBox.Opacity <= 0.0)
			{
				OverlayBox.SetCurrentValue(UIElement.VisibilityProperty, Visibility.Hidden);
				tcs.SetResult(null);
				return tcs.Task;
			}
			base.Dispatcher.VerifyAccess();
			Storyboard overlayFadeOut = OverlayFadeOut;
			Storyboard sb = ((overlayFadeOut != null) ? overlayFadeOut.Clone() : null);
			_overlayStoryboard = sb;
			DoubleAnimation animation;
			if (CanUseOverlayFadingStoryboard(sb, out animation))
			{
				animation.To = 0.0;
				EventHandler completionHandler = null;
				completionHandler = delegate
				{
					sb.Completed -= completionHandler;
					if (_overlayStoryboard == sb)
					{
						OverlayBox.SetCurrentValue(UIElement.VisibilityProperty, Visibility.Hidden);
						_overlayStoryboard = null;
					}
					tcs.TrySetResult(null);
				};
				sb.Completed += completionHandler;
				OverlayBox.BeginStoryboard(sb);
			}
			else
			{
				HideOverlay();
				tcs.TrySetResult(null);
			}
			_border.BorderBrush = _initBorderBrush;
			EventHandler overlayVisibilityChanged = this.OverlayVisibilityChanged;
			if (overlayVisibilityChanged != null)
			{
				overlayVisibilityChanged(this, EventArgs.Empty);
			}
			return tcs.Task;
		}

		public bool IsOverlayVisible()
		{
			if (OverlayBox == null)
			{
				throw new InvalidOperationException("OverlayBox can not be founded in this ThemedWindow's template. Are you calling this before the window has loaded?");
			}
			return OverlayBox.Visibility == Visibility.Visible && OverlayBox.Opacity >= OverlayOpacity;
		}

		public void ShowOverlay()
		{
			OverlayBox.SetCurrentValue(UIElement.VisibilityProperty, Visibility.Visible);
			OverlayBox.SetCurrentValue(UIElement.OpacityProperty, OverlayOpacity);
			_border.BorderBrush = Brushes.Transparent;
			EventHandler overlayVisibilityChanged = this.OverlayVisibilityChanged;
			if (overlayVisibilityChanged != null)
			{
				overlayVisibilityChanged(this, EventArgs.Empty);
			}
		}

		public void HideOverlay()
		{
			OverlayBox.SetCurrentValue(UIElement.OpacityProperty, 0.0);
			OverlayBox.SetCurrentValue(UIElement.VisibilityProperty, Visibility.Hidden);
			_border.BorderBrush = _initBorderBrush;
			EventHandler overlayVisibilityChanged = this.OverlayVisibilityChanged;
			if (overlayVisibilityChanged != null)
			{
				overlayVisibilityChanged(this, EventArgs.Empty);
			}
		}

		public async Task InvokeWithIndeterminateProgress(Task task)
		{
			EnableIndeterminateProgress = true;
			await task;
			EnableIndeterminateProgress = false;
		}

		public async Task<T> InvokeWithIndeterminateProgress<T>(Task<T> task)
		{
			EnableIndeterminateProgress = true;
			T result = await task;
			EnableIndeterminateProgress = false;
			return result;
		}

		public void InvokeWithIndeterminateProgress(Action action)
		{
			EnableIndeterminateProgress = true;
			action();
			EnableIndeterminateProgress = false;
		}

		public async void ShowNotification(string text, NotificationPosition position = NotificationPosition.Top, int millisecondsToClose = 1000)
		{
			ShowNotification(text, 0.333, position, millisecondsToClose);
		}

		public async void ShowNotification(string text, double windowWidthFraction, NotificationPosition position = NotificationPosition.Top, int millisecondsToClose = 1000)
		{
			NotificationContext.Text = text;
			NotificationContext.WindowWidthFraction = windowWidthFraction;
			switch (position)
			{
			case NotificationPosition.Top:
				NotificationContext.HorizontalAlignment = HorizontalAlignment.Center;
				NotificationContext.VerticalAlignment = VerticalAlignment.Top;
				break;
			case NotificationPosition.Bottom:
				NotificationContext.HorizontalAlignment = HorizontalAlignment.Center;
				NotificationContext.VerticalAlignment = VerticalAlignment.Bottom;
				break;
			case NotificationPosition.TopLeft:
				NotificationContext.HorizontalAlignment = HorizontalAlignment.Left;
				NotificationContext.VerticalAlignment = VerticalAlignment.Top;
				break;
			case NotificationPosition.TopRight:
				NotificationContext.HorizontalAlignment = HorizontalAlignment.Right;
				NotificationContext.VerticalAlignment = VerticalAlignment.Top;
				break;
			case NotificationPosition.BottomLeft:
				NotificationContext.HorizontalAlignment = HorizontalAlignment.Left;
				NotificationContext.VerticalAlignment = VerticalAlignment.Bottom;
				break;
			case NotificationPosition.BottomRight:
				NotificationContext.HorizontalAlignment = HorizontalAlignment.Right;
				NotificationContext.VerticalAlignment = VerticalAlignment.Bottom;
				break;
			default:
				throw new ArgumentOutOfRangeException("position", position, null);
			}
			NotificationContext.TranslateParams.From = ((NotificationContext.VerticalAlignment == VerticalAlignment.Top) ? new Point(0.0, -20.0) : new Point(0.0, 20.0));
			NotificationContext.IsOpen = true;
			await Task.Delay(millisecondsToClose);
			NotificationContext.IsOpen = false;
		}

		private void NewYearDecoration()
		{
			try
			{
				Border border = GetTemplateChild("NewYearDecorationBackground") as Border;
				if (border == null)
				{
					return;
				}
				Grid grid = GetTemplateChild("MainGrid") as Grid;
				if (grid != null)
				{
					bool flag = true;
					bool result;
					if (IsInDate() && (!bool.TryParse(RegistryHelpers.GetValue("NewYearDecoration"), out result) || result))
					{
						flag = false;
						border.Opacity = (ThemeManager.GetTheme(base.Resources).IsDark ? 0.5 : 0.3);
					}
					if (flag)
					{
						grid.Children.Remove(border);
					}
				}
			}
			catch
			{
			}
		}

		private bool IsInDate()
		{
			DateTime now = DateTime.Now;
			int year = now.Year;
			DateTime dateTime = new DateTime(year, 12, 25);
			DateTime dateTime2 = new DateTime(year + 1, 1, 7);
			if (now.Month == 1 && now.Day <= 7)
			{
				dateTime = new DateTime(year - 1, 12, 25);
			}
			if (now >= dateTime && now <= dateTime2)
			{
				return true;
			}
			return false;
		}

		public virtual IWindowPlacementSettings GetWindowPlacementSettings()
		{
			return WindowPlacementSettings ?? new WindowApplicationSettings(this);
		}
	}
}
