using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace WpfThemes.Controls
{
	public static class ControlsAssist
	{
		public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.RegisterAttached("CornerRadius", typeof(CornerRadius), typeof(ControlsAssist), new FrameworkPropertyMetadata(new CornerRadius(0.0), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

		public static readonly DependencyProperty ContentCharacterCasingProperty = DependencyProperty.RegisterAttached("ContentCharacterCasing", typeof(CharacterCasing), typeof(ControlsAssist), new FrameworkPropertyMetadata(CharacterCasing.Normal, FrameworkPropertyMetadataOptions.AffectsMeasure), (object value) => CharacterCasing.Normal <= (CharacterCasing)value && (CharacterCasing)value <= CharacterCasing.Upper);

		public static readonly DependencyProperty HeaderFontFamilyProperty = DependencyProperty.RegisterAttached("HeaderFontFamily", typeof(FontFamily), typeof(ControlsAssist), new FrameworkPropertyMetadata(SystemFonts.MessageFontFamily));

		public static readonly DependencyProperty HeaderFontSizeProperty = DependencyProperty.RegisterAttached("HeaderFontSize", typeof(double), typeof(ControlsAssist), new FrameworkPropertyMetadata(SystemFonts.MessageFontSize));

		public static readonly DependencyProperty HeaderFontStretchProperty = DependencyProperty.RegisterAttached("HeaderFontStretch", typeof(FontStretch), typeof(ControlsAssist), new FrameworkPropertyMetadata(TextElement.FontStretchProperty.DefaultMetadata.DefaultValue));

		public static readonly DependencyProperty HeaderFontWeightProperty = DependencyProperty.RegisterAttached("HeaderFontWeight", typeof(FontWeight), typeof(ControlsAssist), new FrameworkPropertyMetadata(SystemFonts.MessageFontWeight));

		public static readonly DependencyProperty HeaderMarginProperty = DependencyProperty.RegisterAttached("HeaderMargin", typeof(Thickness), typeof(ControlsAssist), new UIPropertyMetadata(default(Thickness)));

		public static readonly DependencyProperty FocusBorderBrushProperty = DependencyProperty.RegisterAttached("FocusBorderBrush", typeof(Brush), typeof(ControlsAssist), new FrameworkPropertyMetadata(Brushes.Transparent, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

		public static readonly DependencyProperty MouseOverBorderBrushProperty = DependencyProperty.RegisterAttached("MouseOverBorderBrush", typeof(Brush), typeof(ControlsAssist), new FrameworkPropertyMetadata(Brushes.Transparent, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

		public static readonly DependencyProperty IsFocusedProperty = DependencyProperty.RegisterAttached("IsFocused", typeof(bool?), typeof(ControlsAssist), new FrameworkPropertyMetadata(IsFocusedChanged)
		{
			BindsTwoWayByDefault = true
		});

		[Category("WpfThemes")]
		public static CornerRadius GetCornerRadius(UIElement element)
		{
			return (CornerRadius)element.GetValue(CornerRadiusProperty);
		}

		public static void SetCornerRadius(UIElement element, CornerRadius value)
		{
			element.SetValue(CornerRadiusProperty, value);
		}

		[Category("WpfThemes")]
		[AttachedPropertyBrowsableForType(typeof(ContentControl))]
		[AttachedPropertyBrowsableForType(typeof(WindowCommands))]
		public static CharacterCasing GetContentCharacterCasing(UIElement element)
		{
			return (CharacterCasing)element.GetValue(ContentCharacterCasingProperty);
		}

		public static void SetContentCharacterCasing(UIElement element, CharacterCasing value)
		{
			element.SetValue(ContentCharacterCasingProperty, value);
		}

		[Category("WpfThemes")]
		[AttachedPropertyBrowsableForType(typeof(HeaderedContentControl))]
		[AttachedPropertyBrowsableForType(typeof(TabControl))]
		[AttachedPropertyBrowsableForType(typeof(Flyout))]
		public static FontFamily GetHeaderFontFamily(UIElement element)
		{
			return (FontFamily)element.GetValue(HeaderFontFamilyProperty);
		}

		public static void SetHeaderFontFamily(UIElement element, FontFamily value)
		{
			element.SetValue(HeaderFontFamilyProperty, value);
		}

		[Category("WpfThemes")]
		[AttachedPropertyBrowsableForType(typeof(HeaderedContentControl))]
		[AttachedPropertyBrowsableForType(typeof(TabControl))]
		[AttachedPropertyBrowsableForType(typeof(Flyout))]
		public static double GetHeaderFontSize(UIElement element)
		{
			return (double)element.GetValue(HeaderFontSizeProperty);
		}

		public static void SetHeaderFontSize(UIElement element, double value)
		{
			element.SetValue(HeaderFontSizeProperty, value);
		}

		[Category("WpfThemes")]
		[AttachedPropertyBrowsableForType(typeof(HeaderedContentControl))]
		[AttachedPropertyBrowsableForType(typeof(TabControl))]
		[AttachedPropertyBrowsableForType(typeof(Flyout))]
		public static FontStretch GetHeaderFontStretch(UIElement element)
		{
			return (FontStretch)element.GetValue(HeaderFontStretchProperty);
		}

		public static void SetHeaderFontStretch(UIElement element, FontStretch value)
		{
			element.SetValue(HeaderFontStretchProperty, value);
		}

		[Category("WpfThemes")]
		[AttachedPropertyBrowsableForType(typeof(HeaderedContentControl))]
		[AttachedPropertyBrowsableForType(typeof(TabControl))]
		[AttachedPropertyBrowsableForType(typeof(Flyout))]
		public static FontWeight GetHeaderFontWeight(UIElement element)
		{
			return (FontWeight)element.GetValue(HeaderFontWeightProperty);
		}

		public static void SetHeaderFontWeight(UIElement element, FontWeight value)
		{
			element.SetValue(HeaderFontWeightProperty, value);
		}

		[Category("WpfThemes")]
		[AttachedPropertyBrowsableForType(typeof(HeaderedContentControl))]
		[AttachedPropertyBrowsableForType(typeof(Flyout))]
		public static Thickness GetHeaderMargin(UIElement element)
		{
			return (Thickness)element.GetValue(HeaderMarginProperty);
		}

		public static void SetHeaderMargin(UIElement element, Thickness value)
		{
			element.SetValue(HeaderMarginProperty, value);
		}

		public static void SetFocusBorderBrush(DependencyObject obj, Brush value)
		{
			obj.SetValue(FocusBorderBrushProperty, value);
		}

		[Category("WpfThemes")]
		[AttachedPropertyBrowsableForType(typeof(TextBox))]
		[AttachedPropertyBrowsableForType(typeof(CheckBox))]
		[AttachedPropertyBrowsableForType(typeof(RadioButton))]
		[AttachedPropertyBrowsableForType(typeof(DatePicker))]
		[AttachedPropertyBrowsableForType(typeof(ComboBox))]
		public static Brush GetFocusBorderBrush(DependencyObject obj)
		{
			return (Brush)obj.GetValue(FocusBorderBrushProperty);
		}

		public static void SetMouseOverBorderBrush(DependencyObject obj, Brush value)
		{
			obj.SetValue(MouseOverBorderBrushProperty, value);
		}

		[Category("WpfThemes")]
		[AttachedPropertyBrowsableForType(typeof(TextBox))]
		[AttachedPropertyBrowsableForType(typeof(CheckBox))]
		[AttachedPropertyBrowsableForType(typeof(RadioButton))]
		[AttachedPropertyBrowsableForType(typeof(DatePicker))]
		[AttachedPropertyBrowsableForType(typeof(ComboBox))]
		public static Brush GetMouseOverBorderBrush(DependencyObject obj)
		{
			return (Brush)obj.GetValue(MouseOverBorderBrushProperty);
		}

		[Category("WpfThemes")]
		[AttachedPropertyBrowsableForType(typeof(TextBox))]
		[AttachedPropertyBrowsableForType(typeof(RichTextBox))]
		[AttachedPropertyBrowsableForType(typeof(NumericBox))]
		[AttachedPropertyBrowsableForType(typeof(PasswordBox))]
		[AttachedPropertyBrowsableForType(typeof(DatePicker))]
		public static bool? GetIsFocused(DependencyObject element)
		{
			return (bool?)element.GetValue(IsFocusedProperty);
		}

		[Category("WpfThemes")]
		[AttachedPropertyBrowsableForType(typeof(TextBox))]
		[AttachedPropertyBrowsableForType(typeof(RichTextBox))]
		[AttachedPropertyBrowsableForType(typeof(NumericBox))]
		[AttachedPropertyBrowsableForType(typeof(PasswordBox))]
		[AttachedPropertyBrowsableForType(typeof(DatePicker))]
		public static void SetIsFocused(DependencyObject element, bool? value)
		{
			element.SetValue(IsFocusedProperty, value);
		}

		private static void IsFocusedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			FrameworkElement frameworkElement = (FrameworkElement)d;
			if (e.OldValue == null)
			{
				frameworkElement.GotFocus += FrameworkElement_GotFocus;
				frameworkElement.LostFocus += FrameworkElement_LostFocus;
			}
			if (!frameworkElement.IsVisible)
			{
				frameworkElement.IsVisibleChanged += FrameworkElement_IsVisibleChanged;
			}
			if (e.NewValue != null && (bool)e.NewValue)
			{
				frameworkElement.Focus();
			}
		}

		private static void FrameworkElement_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			FrameworkElement frameworkElement = (FrameworkElement)sender;
			if (frameworkElement.IsVisible && (bool)frameworkElement.GetValue(IsFocusedProperty))
			{
				frameworkElement.IsVisibleChanged -= FrameworkElement_IsVisibleChanged;
				frameworkElement.Focus();
			}
		}

		private static void FrameworkElement_GotFocus(object sender, RoutedEventArgs e)
		{
			((FrameworkElement)sender).SetValue(IsFocusedProperty, true);
		}

		private static void FrameworkElement_LostFocus(object sender, RoutedEventArgs e)
		{
			((FrameworkElement)sender).SetValue(IsFocusedProperty, false);
		}
	}
}
