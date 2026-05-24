using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WpfThemes.ColorPicker.Core.Utilities;
using WpfThemes.ColorPicker.Primitives;

namespace WpfThemes.ColorPicker.Controls
{
	[TemplatePart(Name = "PART_ColorShadingCanvas", Type = typeof(Canvas))]
	[TemplatePart(Name = "PART_ColorShadeSelector", Type = typeof(Canvas))]
	[TemplatePart(Name = "PART_SpectrumSlider", Type = typeof(ColorSpectrumSlider))]
	[TemplatePart(Name = "PART_HexadecimalTextBox", Type = typeof(TextBox))]
	public class ColorCanvas : Control
	{
		private const string PART_ColorShadingCanvas = "PART_ColorShadingCanvas";

		private const string PART_ColorShadeSelector = "PART_ColorShadeSelector";

		private const string PART_SpectrumSlider = "PART_SpectrumSlider";

		private const string PART_HexadecimalTextBox = "PART_HexadecimalTextBox";

		private TranslateTransform _colorShadeSelectorTransform = new TranslateTransform();

		private Canvas _colorShadingCanvas;

		private Canvas _colorShadeSelector;

		private ColorSpectrumSlider _spectrumSlider;

		private TextBox _hexadecimalTextBox;

		private Point? _currentColorPosition;

		private bool _surpressPropertyChanged;

		public static readonly DependencyProperty SelectedColorProperty;

		public static readonly DependencyProperty AProperty;

		public static readonly DependencyProperty RProperty;

		public static readonly DependencyProperty GProperty;

		public static readonly DependencyProperty BProperty;

		public static readonly DependencyProperty HProperty;

		public static readonly DependencyProperty SProperty;

		public static readonly DependencyProperty VProperty;

		[Obsolete]
		public static readonly DependencyProperty DisplayColorSpaceProperty;

		public static readonly DependencyProperty HexadecimalStringProperty;

		public static readonly DependencyProperty UsingAlphaChannelProperty;

		public static readonly RoutedEvent SelectedColorChangedEvent;

		public Color? SelectedColor
		{
			get
			{
				return (Color?)GetValue(SelectedColorProperty);
			}
			set
			{
				SetValue(SelectedColorProperty, value);
			}
		}

		public byte A
		{
			get
			{
				return (byte)GetValue(AProperty);
			}
			set
			{
				SetValue(AProperty, value);
			}
		}

		public byte R
		{
			get
			{
				return (byte)GetValue(RProperty);
			}
			set
			{
				SetValue(RProperty, value);
			}
		}

		public byte G
		{
			get
			{
				return (byte)GetValue(GProperty);
			}
			set
			{
				SetValue(GProperty, value);
			}
		}

		public byte B
		{
			get
			{
				return (byte)GetValue(BProperty);
			}
			set
			{
				SetValue(BProperty, value);
			}
		}

		public double H
		{
			get
			{
				return (double)GetValue(HProperty);
			}
			set
			{
				SetValue(HProperty, value);
			}
		}

		public double S
		{
			get
			{
				return (double)GetValue(SProperty);
			}
			set
			{
				SetValue(SProperty, value);
			}
		}

		public double V
		{
			get
			{
				return (double)GetValue(VProperty);
			}
			set
			{
				SetValue(VProperty, value);
			}
		}

		[Obsolete]
		public ColorSpace DisplayColorSpace
		{
			get
			{
				return (ColorSpace)GetValue(DisplayColorSpaceProperty);
			}
			set
			{
				SetValue(DisplayColorSpaceProperty, value);
			}
		}

		public string HexadecimalString
		{
			get
			{
				return (string)GetValue(HexadecimalStringProperty);
			}
			set
			{
				SetValue(HexadecimalStringProperty, value);
			}
		}

		public bool UsingAlphaChannel
		{
			get
			{
				return (bool)GetValue(UsingAlphaChannelProperty);
			}
			set
			{
				SetValue(UsingAlphaChannelProperty, value);
			}
		}

		public event RoutedPropertyChangedEventHandler<Color?> SelectedColorChanged
		{
			add
			{
				AddHandler(SelectedColorChangedEvent, value);
			}
			remove
			{
				RemoveHandler(SelectedColorChangedEvent, value);
			}
		}

		static ColorCanvas()
		{
			SelectedColorProperty = DependencyProperty.Register("SelectedColor", typeof(Color?), typeof(ColorCanvas), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedColorChanged));
			AProperty = DependencyProperty.Register("A", typeof(byte), typeof(ColorCanvas), new UIPropertyMetadata(byte.MaxValue, OnAChanged));
			RProperty = DependencyProperty.Register("R", typeof(byte), typeof(ColorCanvas), new UIPropertyMetadata((byte)0, OnRChanged));
			GProperty = DependencyProperty.Register("G", typeof(byte), typeof(ColorCanvas), new UIPropertyMetadata((byte)0, OnGChanged));
			BProperty = DependencyProperty.Register("B", typeof(byte), typeof(ColorCanvas), new UIPropertyMetadata((byte)0, OnBChanged));
			HProperty = DependencyProperty.Register("H", typeof(double), typeof(ColorCanvas), new PropertyMetadata(0.0, OnHChanged));
			SProperty = DependencyProperty.Register("S", typeof(double), typeof(ColorCanvas), new PropertyMetadata(0.0, OnSChanged));
			VProperty = DependencyProperty.Register("V", typeof(double), typeof(ColorCanvas), new PropertyMetadata(0.0, OnVChanged));
			DisplayColorSpaceProperty = DependencyProperty.Register("DisplayColorSpace", typeof(ColorSpace), typeof(ColorCanvas), new PropertyMetadata(ColorSpace.RGB));
			HexadecimalStringProperty = DependencyProperty.Register("HexadecimalString", typeof(string), typeof(ColorCanvas), new UIPropertyMetadata("", OnHexadecimalStringChanged, OnCoerceHexadecimalString));
			UsingAlphaChannelProperty = DependencyProperty.Register("UsingAlphaChannel", typeof(bool), typeof(ColorCanvas), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnUsingAlphaChannelPropertyChanged));
			SelectedColorChangedEvent = EventManager.RegisterRoutedEvent("SelectedColorChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<Color?>), typeof(ColorCanvas));
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ColorCanvas), new FrameworkPropertyMetadata(typeof(ColorCanvas)));
		}

		private static void OnSelectedColorChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
		{
			ColorCanvas colorCanvas = o as ColorCanvas;
			if (colorCanvas != null)
			{
				colorCanvas.OnSelectedColorChanged((Color?)e.OldValue, (Color?)e.NewValue);
			}
		}

		protected virtual void OnSelectedColorChanged(Color? oldValue, Color? newValue)
		{
			SetHexadecimalStringProperty(ColorUtilities.GetFormatedColorString(newValue, UsingAlphaChannel), false);
			UpdateRGBValues(newValue);
			UpdateColorShadeSelectorPosition(newValue);
			RoutedPropertyChangedEventArgs<Color?> routedPropertyChangedEventArgs = new RoutedPropertyChangedEventArgs<Color?>(oldValue, newValue);
			routedPropertyChangedEventArgs.RoutedEvent = SelectedColorChangedEvent;
			RaiseEvent(routedPropertyChangedEventArgs);
		}

		private static void OnAChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
		{
			ColorCanvas colorCanvas = o as ColorCanvas;
			if (colorCanvas != null)
			{
				colorCanvas.OnAChanged((byte)e.OldValue, (byte)e.NewValue);
			}
		}

		protected virtual void OnAChanged(byte oldValue, byte newValue)
		{
			if (!_surpressPropertyChanged)
			{
				UpdateSelectedColor();
			}
		}

		private static void OnRChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
		{
			ColorCanvas colorCanvas = o as ColorCanvas;
			if (colorCanvas != null)
			{
				colorCanvas.OnRChanged((byte)e.OldValue, (byte)e.NewValue);
			}
		}

		protected virtual void OnRChanged(byte oldValue, byte newValue)
		{
			if (!_surpressPropertyChanged)
			{
				UpdateSelectedColor();
			}
		}

		private static void OnGChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
		{
			ColorCanvas colorCanvas = o as ColorCanvas;
			if (colorCanvas != null)
			{
				colorCanvas.OnGChanged((byte)e.OldValue, (byte)e.NewValue);
			}
		}

		protected virtual void OnGChanged(byte oldValue, byte newValue)
		{
			if (!_surpressPropertyChanged)
			{
				UpdateSelectedColor();
			}
		}

		private static void OnBChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
		{
			ColorCanvas colorCanvas = o as ColorCanvas;
			if (colorCanvas != null)
			{
				colorCanvas.OnBChanged((byte)e.OldValue, (byte)e.NewValue);
			}
		}

		protected virtual void OnBChanged(byte oldValue, byte newValue)
		{
			if (!_surpressPropertyChanged)
			{
				UpdateSelectedColor();
			}
		}

		private static void OnHChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ColorCanvas colorCanvas = d as ColorCanvas;
			if (colorCanvas != null)
			{
				colorCanvas.OnHChanged((double)e.OldValue, (double)e.NewValue);
			}
		}

		protected virtual void OnHChanged(double oldValue, double newValue)
		{
			if (!_surpressPropertyChanged)
			{
				UpdateSelectedColorFromHSV(H, S, V);
			}
		}

		private static void OnSChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ColorCanvas colorCanvas = d as ColorCanvas;
			if (colorCanvas != null)
			{
				colorCanvas.OnSChanged((double)e.OldValue, (double)e.NewValue);
			}
		}

		protected virtual void OnSChanged(double oldValue, double newValue)
		{
			if (!_surpressPropertyChanged)
			{
				UpdateSelectedColorFromHSV(H, S, V);
			}
		}

		private static void OnVChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ColorCanvas colorCanvas = d as ColorCanvas;
			if (colorCanvas != null)
			{
				colorCanvas.OnVChanged((double)e.OldValue, (double)e.NewValue);
			}
		}

		protected virtual void OnVChanged(double oldValue, double newValue)
		{
			if (!_surpressPropertyChanged)
			{
				UpdateSelectedColorFromHSV(H, S, V);
			}
		}

		private static void OnHexadecimalStringChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
		{
			ColorCanvas colorCanvas = o as ColorCanvas;
			if (colorCanvas != null)
			{
				colorCanvas.OnHexadecimalStringChanged((string)e.OldValue, (string)e.NewValue);
			}
		}

		protected virtual void OnHexadecimalStringChanged(string oldValue, string newValue)
		{
			string formatedColorString = GetFormatedColorString(newValue);
			string formatedColorString2 = ColorUtilities.GetFormatedColorString(SelectedColor, UsingAlphaChannel);
			if (!formatedColorString2.Equals(formatedColorString))
			{
				Color? color = null;
				if (!string.IsNullOrEmpty(formatedColorString))
				{
					color = (Color)ConvertFromString(formatedColorString);
				}
				UpdateSelectedColor(color);
			}
			SetHexadecimalTextBoxTextProperty(newValue);
		}

		private static object OnCoerceHexadecimalString(DependencyObject d, object basevalue)
		{
			ColorCanvas colorCanvas = (ColorCanvas)d;
			if (colorCanvas == null)
			{
				return basevalue;
			}
			return colorCanvas.OnCoerceHexadecimalString(basevalue);
		}

		private object OnCoerceHexadecimalString(object newValue)
		{
			string text = newValue as string;
			string text2 = text;
			try
			{
				if (!string.IsNullOrEmpty(text2))
				{
					ConvertFromString(text);
				}
			}
			catch
			{
				throw new InvalidDataException("Color provided is not in the correct format.");
			}
			return text2;
		}

		private static void OnUsingAlphaChannelPropertyChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
		{
			ColorCanvas colorCanvas = o as ColorCanvas;
			if (colorCanvas != null)
			{
				colorCanvas.OnUsingAlphaChannelChanged();
			}
		}

		protected virtual void OnUsingAlphaChannelChanged()
		{
			SetHexadecimalStringProperty(ColorUtilities.GetFormatedColorString(SelectedColor, UsingAlphaChannel), false);
		}

		public override void OnApplyTemplate()
		{
			base.OnApplyTemplate();
			if (_colorShadingCanvas != null)
			{
				_colorShadingCanvas.MouseLeftButtonDown -= ColorShadingCanvas_MouseLeftButtonDown;
				_colorShadingCanvas.MouseLeftButtonUp -= ColorShadingCanvas_MouseLeftButtonUp;
				_colorShadingCanvas.MouseMove -= ColorShadingCanvas_MouseMove;
				_colorShadingCanvas.SizeChanged -= ColorShadingCanvas_SizeChanged;
				_colorShadingCanvas.Loaded -= _colorShadingCanvas_Loaded;
			}
			_colorShadingCanvas = GetTemplateChild("PART_ColorShadingCanvas") as Canvas;
			if (_colorShadingCanvas != null)
			{
				_colorShadingCanvas.MouseLeftButtonDown += ColorShadingCanvas_MouseLeftButtonDown;
				_colorShadingCanvas.MouseLeftButtonUp += ColorShadingCanvas_MouseLeftButtonUp;
				_colorShadingCanvas.MouseMove += ColorShadingCanvas_MouseMove;
				_colorShadingCanvas.SizeChanged += ColorShadingCanvas_SizeChanged;
				_colorShadingCanvas.Loaded += _colorShadingCanvas_Loaded;
			}
			_colorShadeSelector = GetTemplateChild("PART_ColorShadeSelector") as Canvas;
			if (_colorShadeSelector != null)
			{
				_colorShadeSelector.RenderTransform = _colorShadeSelectorTransform;
			}
			if (_spectrumSlider != null)
			{
				_spectrumSlider.ValueChanged -= SpectrumSlider_ValueChanged;
			}
			_spectrumSlider = GetTemplateChild("PART_SpectrumSlider") as ColorSpectrumSlider;
			if (_spectrumSlider != null)
			{
				_spectrumSlider.ValueChanged += SpectrumSlider_ValueChanged;
			}
			if (_hexadecimalTextBox != null)
			{
				_hexadecimalTextBox.LostFocus -= HexadecimalTextBox_LostFocus;
				_hexadecimalTextBox.TextChanged -= HexadecimalTextBoxOnTextChanged;
			}
			_hexadecimalTextBox = GetTemplateChild("PART_HexadecimalTextBox") as TextBox;
			if (_hexadecimalTextBox != null)
			{
				_hexadecimalTextBox.LostFocus += HexadecimalTextBox_LostFocus;
				_hexadecimalTextBox.TextChanged += HexadecimalTextBoxOnTextChanged;
			}
			UpdateRGBValues(SelectedColor);
			UpdateColorShadeSelectorPosition(SelectedColor);
			SetHexadecimalTextBoxTextProperty(ColorUtilities.GetFormatedColorString(SelectedColor, UsingAlphaChannel));
		}

		private void _colorShadingCanvas_Loaded(object sender, RoutedEventArgs e)
		{
			if (SelectedColor.HasValue)
			{
				Color? selectedColor = SelectedColor;
				SelectedColor = Color.FromArgb(0, 0, 0, 0);
				SelectedColor = Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
				SelectedColor = selectedColor;
			}
		}

		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (e.Key == Key.Return && e.OriginalSource is TextBox)
			{
				TextBox textBox = (TextBox)e.OriginalSource;
				if (textBox.Name == "PART_HexadecimalTextBox")
				{
					SetHexadecimalStringProperty(textBox.Text, true);
				}
			}
		}

		private void ColorShadingCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			Point position = e.GetPosition(_colorShadingCanvas);
			UpdateColorShadeSelectorPositionAndCalculateColor(position, true);
			_colorShadingCanvas.CaptureMouse();
			e.Handled = true;
		}

		private void ColorShadingCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			_colorShadingCanvas.ReleaseMouseCapture();
		}

		private void ColorShadingCanvas_MouseMove(object sender, MouseEventArgs e)
		{
			if (e.LeftButton == MouseButtonState.Pressed)
			{
				Point position = e.GetPosition(_colorShadingCanvas);
				UpdateColorShadeSelectorPositionAndCalculateColor(position, true);
				Mouse.Synchronize();
			}
		}

		private void ColorShadingCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			if (_currentColorPosition.HasValue)
			{
				Point point = default(Point);
				point.X = _currentColorPosition.Value.X * e.NewSize.Width;
				point.Y = _currentColorPosition.Value.Y * e.NewSize.Height;
				Point p = point;
				UpdateColorShadeSelectorPositionAndCalculateColor(p, false);
			}
		}

		private void SpectrumSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
		{
			if (_currentColorPosition.HasValue && SelectedColor.HasValue)
			{
				CalculateColor(_currentColorPosition.Value);
			}
		}

		private void HexadecimalTextBox_LostFocus(object sender, RoutedEventArgs e)
		{
			TextBox textBox = sender as TextBox;
			SetHexadecimalStringProperty(textBox.Text, true);
		}

		private void HexadecimalTextBoxOnTextChanged(object sender, TextChangedEventArgs e)
		{
			TextBox textBox = sender as TextBox;
			SetHexadecimalStringProperty(textBox.Text, true);
			textBox.CaretIndex = textBox.Text.Length;
		}

		private void UpdateSelectedColorFromHSV(double hue, double saturation, double value)
		{
			Color color = HsvColor.RGBFromHSV(new HsvColor(hue, saturation, value));
			UpdateRGBValues(Color.FromArgb(A, color.R, color.G, color.B));
			UpdateSelectedColor();
		}

		private void UpdateSelectedColor()
		{
			SelectedColor = Color.FromArgb(A, R, G, B);
		}

		private void UpdateSelectedColor(Color? color)
		{
			SelectedColor = (color.HasValue ? new Color?(Color.FromArgb(color.Value.A, color.Value.R, color.Value.G, color.Value.B)) : null);
		}

		private void UpdateRGBValues(Color? color)
		{
			if (color.HasValue)
			{
				_surpressPropertyChanged = true;
				A = color.Value.A;
				R = color.Value.R;
				G = color.Value.G;
				B = color.Value.B;
				HsvColor hsvColor = HsvColor.RGBToHSV(color);
				H = hsvColor.Hue;
				S = hsvColor.Saturation;
				V = hsvColor.Value;
				_surpressPropertyChanged = false;
			}
		}

		private void UpdateColorShadeSelectorPositionAndCalculateColor(Point p, bool calculateColor)
		{
			if (p.Y < 0.0)
			{
				p.Y = 0.0;
			}
			if (p.X < 0.0)
			{
				p.X = 0.0;
			}
			if (p.X > _colorShadingCanvas.ActualWidth)
			{
				p.X = _colorShadingCanvas.ActualWidth;
			}
			if (p.Y > _colorShadingCanvas.ActualHeight)
			{
				p.Y = _colorShadingCanvas.ActualHeight;
			}
			_colorShadeSelectorTransform.X = p.X - _colorShadeSelector.Width / 2.0;
			_colorShadeSelectorTransform.Y = p.Y - _colorShadeSelector.Height / 2.0;
			p.X /= _colorShadingCanvas.ActualWidth;
			p.Y /= _colorShadingCanvas.ActualHeight;
			_currentColorPosition = p;
			if (calculateColor)
			{
				CalculateColor(p);
			}
		}

		private void UpdateColorShadeSelectorPosition(Color? color)
		{
			if (_spectrumSlider != null && _colorShadingCanvas != null && color.HasValue)
			{
				_currentColorPosition = null;
				HsvColor hsvColor = HsvColor.RGBToHSV(color);
				if (color.Value.R != color.Value.G || color.Value.R != color.Value.B)
				{
					_spectrumSlider.Value = 359.0 - hsvColor.Hue;
				}
				Point value = new Point(hsvColor.Saturation, 1.0 - hsvColor.Value);
				_currentColorPosition = value;
				_colorShadeSelectorTransform.X = value.X * _colorShadingCanvas.Width - 5.0;
				_colorShadeSelectorTransform.Y = value.Y * _colorShadingCanvas.Height - 5.0;
			}
		}

		private void CalculateColor(Point p)
		{
			HsvColor hsvColor = new HsvColor(359.0 - _spectrumSlider.Value, p.X, 1.0 - p.Y);
			Color value = HsvColor.RGBFromHSV(hsvColor);
			value.A = A;
			SelectedColor = value;
			string formatedColorString = ColorUtilities.GetFormatedColorString(SelectedColor, UsingAlphaChannel);
			SetHexadecimalStringProperty(formatedColorString, false);
		}

		private string GetFormatedColorString(string stringToFormat)
		{
			return ColorUtilities.FormatColorString(stringToFormat, UsingAlphaChannel);
		}

		private void SetHexadecimalStringProperty(string newValue, bool modifyFromUI)
		{
			if (modifyFromUI)
			{
				try
				{
					if (!string.IsNullOrEmpty(newValue))
					{
						ConvertFromString(newValue);
					}
					HexadecimalString = newValue;
					return;
				}
				catch
				{
					SetHexadecimalTextBoxTextProperty(HexadecimalString);
					return;
				}
			}
			HexadecimalString = newValue;
		}

		private void SetHexadecimalTextBoxTextProperty(string newValue)
		{
			if (_hexadecimalTextBox != null)
			{
				_hexadecimalTextBox.Text = newValue;
			}
		}

		private object ConvertFromString(string colorValue)
		{
			if (colorValue == null)
			{
				return null;
			}
			if (colorValue.Length < 8)
			{
				int num = 0;
				while (colorValue.Length < 8)
				{
					colorValue += "0";
					num++;
				}
			}
			return ColorConverter.ConvertFromString("#" + colorValue);
		}
	}
}
