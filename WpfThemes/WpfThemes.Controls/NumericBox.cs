using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using WpfThemes.Controls.ValueBoxes;

namespace WpfThemes.Controls
{
	[TemplatePart(Name = "PART_NumericUp", Type = typeof(RepeatButton))]
	[TemplatePart(Name = "PART_NumericDown", Type = typeof(RepeatButton))]
	[TemplatePart(Name = "PART_TextBox", Type = typeof(TextBox))]
	public class NumericBox : Control
	{
		public static readonly RoutedEvent ValueIncrementedEvent;

		public static readonly RoutedEvent ValueDecrementedEvent;

		public static readonly RoutedEvent DelayChangedEvent;

		public static readonly RoutedEvent MaximumReachedEvent;

		public static readonly RoutedEvent MinimumReachedEvent;

		public static readonly RoutedEvent ValueChangedEvent;

		public static readonly DependencyProperty DelayProperty;

		public static readonly DependencyProperty TextAlignmentProperty;

		public static readonly DependencyProperty SpeedupProperty;

		public static readonly DependencyProperty IsReadOnlyProperty;

		public static readonly DependencyProperty StringFormatProperty;

		public static readonly DependencyProperty InterceptArrowKeysProperty;

		public static readonly DependencyProperty ValueProperty;

		public static readonly DependencyProperty ButtonsAlignmentProperty;

		public static readonly DependencyProperty DefaultValueProperty;

		public static readonly DependencyProperty MinimumProperty;

		public static readonly DependencyProperty MaximumProperty;

		public static readonly DependencyProperty IntervalProperty;

		public static readonly DependencyProperty InterceptMouseWheelProperty;

		public static readonly DependencyProperty TrackMouseWheelWhenMouseOverProperty;

		public static readonly DependencyProperty HideUpDownButtonsProperty;

		public static readonly DependencyProperty UpDownButtonsWidthProperty;

		public static readonly DependencyProperty UpDownButtonsFocusableProperty;

		public static readonly DependencyProperty InterceptManualEnterProperty;

		public static readonly DependencyProperty ChangeValueOnTextChangedProperty;

		public static readonly DependencyProperty CultureProperty;

		public static readonly DependencyProperty NumericInputModeProperty;

		public static readonly DependencyProperty DecimalPointCorrectionProperty;

		public static readonly DependencyProperty SnapToMultipleOfIntervalProperty;

		public static readonly DependencyProperty ParsingNumberStyleProperty;

		private static readonly Regex RegexStringFormatHexadecimal;

		private const string RawRegexNumberString = "[-+]?(?<![0-9][<DecimalSeparator><GroupSeparator>])[<DecimalSeparator><GroupSeparator>]?[0-9]+(?:[<DecimalSeparator><GroupSeparator>\\s][0-9]+)*[<DecimalSeparator><GroupSeparator>]?[0-9]?(?:[eE][-+]?[0-9]+)?(?!\\.[0-9])";

		private Regex regexNumber = null;

		private static readonly Regex RegexHexadecimal;

		private static readonly Regex RegexStringFormat;

		private const double DefaultInterval = 1.0;

		private const int DefaultDelay = 500;

		private const string ElementNumericDown = "PART_NumericDown";

		private const string ElementNumericUp = "PART_NumericUp";

		private const string ElementTextBox = "PART_TextBox";

		private Lazy<PropertyInfo> _handlesMouseWheelScrolling = new Lazy<PropertyInfo>();

		private double _internalIntervalMultiplierForCalculation = 1.0;

		private double _internalLargeChange = 100.0;

		private double _intervalValueSinceReset;

		private bool _manualChange;

		private RepeatButton _repeatDown;

		private RepeatButton _repeatUp;

		private TextBox _valueTextBox;

		private ScrollViewer _scrollViewer;

		[Bindable(true)]
		[DefaultValue(500)]
		[Category("Behavior")]
		public int Delay
		{
			get
			{
				return (int)GetValue(DelayProperty);
			}
			set
			{
				SetValue(DelayProperty, value);
			}
		}

		[Bindable(true)]
		[Category("Behavior")]
		[DefaultValue(true)]
		public bool InterceptArrowKeys
		{
			get
			{
				return (bool)GetValue(InterceptArrowKeysProperty);
			}
			set
			{
				SetValue(InterceptArrowKeysProperty, value);
			}
		}

		[Category("Behavior")]
		[DefaultValue(true)]
		public bool InterceptMouseWheel
		{
			get
			{
				return (bool)GetValue(InterceptMouseWheelProperty);
			}
			set
			{
				SetValue(InterceptMouseWheelProperty, value);
			}
		}

		[Category("Behavior")]
		[DefaultValue(false)]
		public bool TrackMouseWheelWhenMouseOver
		{
			get
			{
				return (bool)GetValue(TrackMouseWheelWhenMouseOverProperty);
			}
			set
			{
				SetValue(TrackMouseWheelWhenMouseOverProperty, value);
			}
		}

		[Category("Behavior")]
		[DefaultValue(true)]
		public bool InterceptManualEnter
		{
			get
			{
				return (bool)GetValue(InterceptManualEnterProperty);
			}
			set
			{
				SetValue(InterceptManualEnterProperty, value);
			}
		}

		[Category("Behavior")]
		public bool ChangeValueOnTextChanged
		{
			get
			{
				return (bool)GetValue(ChangeValueOnTextChangedProperty);
			}
			set
			{
				SetValue(ChangeValueOnTextChangedProperty, value);
			}
		}

		[Category("Behavior")]
		[DefaultValue(null)]
		public CultureInfo Culture
		{
			get
			{
				return (CultureInfo)GetValue(CultureProperty);
			}
			set
			{
				SetValue(CultureProperty, value);
			}
		}

		[Bindable(true)]
		[Category("Appearance")]
		[DefaultValue(false)]
		public bool HideUpDownButtons
		{
			get
			{
				return (bool)GetValue(HideUpDownButtonsProperty);
			}
			set
			{
				SetValue(HideUpDownButtonsProperty, value);
			}
		}

		[Bindable(true)]
		[Category("Appearance")]
		[DefaultValue(20.0)]
		public double UpDownButtonsWidth
		{
			get
			{
				return (double)GetValue(UpDownButtonsWidthProperty);
			}
			set
			{
				SetValue(UpDownButtonsWidthProperty, value);
			}
		}

		[Bindable(true)]
		[Category("Behavior")]
		[DefaultValue(true)]
		public bool UpDownButtonsFocusable
		{
			get
			{
				return (bool)GetValue(UpDownButtonsFocusableProperty);
			}
			set
			{
				SetValue(UpDownButtonsFocusableProperty, BooleanBoxes.Box(value));
			}
		}

		[Bindable(true)]
		[Category("Appearance")]
		[DefaultValue(ButtonsAlignment.Right)]
		public ButtonsAlignment ButtonsAlignment
		{
			get
			{
				return (ButtonsAlignment)GetValue(ButtonsAlignmentProperty);
			}
			set
			{
				SetValue(ButtonsAlignmentProperty, value);
			}
		}

		[Bindable(true)]
		[Category("Behavior")]
		[DefaultValue(1.0)]
		public double Interval
		{
			get
			{
				return (double)GetValue(IntervalProperty);
			}
			set
			{
				SetValue(IntervalProperty, value);
			}
		}

		[Bindable(true)]
		[Category("Appearance")]
		[DefaultValue(false)]
		public bool IsReadOnly
		{
			get
			{
				return (bool)GetValue(IsReadOnlyProperty);
			}
			set
			{
				SetValue(IsReadOnlyProperty, value);
			}
		}

		[Bindable(true)]
		[Category("Common")]
		[DefaultValue(double.MaxValue)]
		public double Maximum
		{
			get
			{
				return (double)GetValue(MaximumProperty);
			}
			set
			{
				SetValue(MaximumProperty, value);
			}
		}

		[Bindable(true)]
		[Category("Common")]
		[DefaultValue(null)]
		public double? DefaultValue
		{
			get
			{
				return (double?)GetValue(DefaultValueProperty);
			}
			set
			{
				SetValue(DefaultValueProperty, value);
			}
		}

		[Bindable(true)]
		[Category("Common")]
		[DefaultValue(double.MinValue)]
		public double Minimum
		{
			get
			{
				return (double)GetValue(MinimumProperty);
			}
			set
			{
				SetValue(MinimumProperty, value);
			}
		}

		[Category("Common")]
		[DefaultValue(true)]
		public bool Speedup
		{
			get
			{
				return (bool)GetValue(SpeedupProperty);
			}
			set
			{
				SetValue(SpeedupProperty, value);
			}
		}

		[Category("Common")]
		public string StringFormat
		{
			get
			{
				return (string)GetValue(StringFormatProperty);
			}
			set
			{
				SetValue(StringFormatProperty, value);
			}
		}

		[Bindable(true)]
		[Category("Common")]
		[DefaultValue(TextAlignment.Right)]
		public TextAlignment TextAlignment
		{
			get
			{
				return (TextAlignment)GetValue(TextAlignmentProperty);
			}
			set
			{
				SetValue(TextAlignmentProperty, value);
			}
		}

		[Bindable(true)]
		[Category("Common")]
		[DefaultValue(null)]
		public double? Value
		{
			get
			{
				return (double?)GetValue(ValueProperty);
			}
			set
			{
				SetValue(ValueProperty, value);
			}
		}

		private CultureInfo SpecificCultureInfo
		{
			get
			{
				return Culture ?? base.Language.GetSpecificCulture();
			}
		}

		[Category("Common")]
		[DefaultValue(NumericInput.All)]
		public NumericInput NumericInputMode
		{
			get
			{
				return (NumericInput)GetValue(NumericInputModeProperty);
			}
			set
			{
				SetValue(NumericInputModeProperty, value);
			}
		}

		public DecimalPointCorrectionMode DecimalPointCorrection
		{
			get
			{
				return (DecimalPointCorrectionMode)GetValue(DecimalPointCorrectionProperty);
			}
			set
			{
				SetValue(DecimalPointCorrectionProperty, value);
			}
		}

		[Bindable(true)]
		[Category("Common")]
		[DefaultValue(false)]
		public bool SnapToMultipleOfInterval
		{
			get
			{
				return (bool)GetValue(SnapToMultipleOfIntervalProperty);
			}
			set
			{
				SetValue(SnapToMultipleOfIntervalProperty, value);
			}
		}

		[Category("Common")]
		[DefaultValue(NumberStyles.Any)]
		public NumberStyles ParsingNumberStyle
		{
			get
			{
				return (NumberStyles)GetValue(ParsingNumberStyleProperty);
			}
			set
			{
				SetValue(ParsingNumberStyleProperty, value);
			}
		}

		public event RoutedPropertyChangedEventHandler<double?> ValueChanged
		{
			add
			{
				AddHandler(ValueChangedEvent, value);
			}
			remove
			{
				RemoveHandler(ValueChangedEvent, value);
			}
		}

		public event RoutedEventHandler MaximumReached
		{
			add
			{
				AddHandler(MaximumReachedEvent, value);
			}
			remove
			{
				RemoveHandler(MaximumReachedEvent, value);
			}
		}

		public event RoutedEventHandler MinimumReached
		{
			add
			{
				AddHandler(MinimumReachedEvent, value);
			}
			remove
			{
				RemoveHandler(MinimumReachedEvent, value);
			}
		}

		public event NumericBoxChangedRoutedEventHandler ValueIncremented
		{
			add
			{
				AddHandler(ValueIncrementedEvent, value);
			}
			remove
			{
				RemoveHandler(ValueIncrementedEvent, value);
			}
		}

		public event NumericBoxChangedRoutedEventHandler ValueDecremented
		{
			add
			{
				AddHandler(ValueDecrementedEvent, value);
			}
			remove
			{
				RemoveHandler(ValueDecrementedEvent, value);
			}
		}

		public event RoutedEventHandler DelayChanged
		{
			add
			{
				AddHandler(DelayChangedEvent, value);
			}
			remove
			{
				RemoveHandler(DelayChangedEvent, value);
			}
		}

		private static void OnDefaultValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			NumericBox numericBox = (NumericBox)d;
			if (!numericBox.Value.HasValue && numericBox.DefaultValue.HasValue)
			{
				numericBox.SetValueTo(numericBox.DefaultValue.Value);
			}
		}

		private static object CoerceDefaultValue(DependencyObject d, object baseValue)
		{
			if (baseValue is double)
			{
				double num = (double)baseValue;
				if (true)
				{
					double minimum = ((NumericBox)d).Minimum;
					double maximum = ((NumericBox)d).Maximum;
					if (num < minimum)
					{
						return minimum;
					}
					if (num > maximum)
					{
						return maximum;
					}
				}
			}
			return baseValue;
		}

		private static void IsReadOnlyPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
		{
			if (e.OldValue != e.NewValue && e.NewValue != null)
			{
				NumericBox numericBox = (NumericBox)dependencyObject;
				bool flag = (bool)e.NewValue;
				numericBox.ToggleReadOnlyMode(flag || !numericBox.InterceptManualEnter);
			}
		}

		private static void InterceptManualEnterChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
		{
			if (e.OldValue != e.NewValue && e.NewValue != null)
			{
				NumericBox numericBox = (NumericBox)dependencyObject;
				bool flag = (bool)e.NewValue;
				numericBox.ToggleReadOnlyMode(!flag || numericBox.IsReadOnly);
			}
		}

		static NumericBox()
		{
			ValueIncrementedEvent = EventManager.RegisterRoutedEvent("ValueIncremented", RoutingStrategy.Bubble, typeof(NumericBoxChangedRoutedEventHandler), typeof(NumericBox));
			ValueDecrementedEvent = EventManager.RegisterRoutedEvent("ValueDecremented", RoutingStrategy.Bubble, typeof(NumericBoxChangedRoutedEventHandler), typeof(NumericBox));
			DelayChangedEvent = EventManager.RegisterRoutedEvent("DelayChanged", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(NumericBox));
			MaximumReachedEvent = EventManager.RegisterRoutedEvent("MaximumReached", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(NumericBox));
			MinimumReachedEvent = EventManager.RegisterRoutedEvent("MinimumReached", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(NumericBox));
			ValueChangedEvent = EventManager.RegisterRoutedEvent("ValueChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<double?>), typeof(NumericBox));
			DelayProperty = DependencyProperty.Register("Delay", typeof(int), typeof(NumericBox), new FrameworkPropertyMetadata(500, OnDelayChanged), ValidateDelay);
			TextAlignmentProperty = TextBox.TextAlignmentProperty.AddOwner(typeof(NumericBox));
			SpeedupProperty = DependencyProperty.Register("Speedup", typeof(bool), typeof(NumericBox), new FrameworkPropertyMetadata(true, OnSpeedupChanged));
			IsReadOnlyProperty = TextBoxBase.IsReadOnlyProperty.AddOwner(typeof(NumericBox), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits, IsReadOnlyPropertyChangedCallback));
			StringFormatProperty = DependencyProperty.Register("StringFormat", typeof(string), typeof(NumericBox), new FrameworkPropertyMetadata(string.Empty, OnStringFormatChanged, CoerceStringFormat));
			InterceptArrowKeysProperty = DependencyProperty.Register("InterceptArrowKeys", typeof(bool), typeof(NumericBox), new FrameworkPropertyMetadata(true));
			ValueProperty = DependencyProperty.Register("Value", typeof(double?), typeof(NumericBox), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged, CoerceValue));
			ButtonsAlignmentProperty = DependencyProperty.Register("ButtonsAlignment", typeof(ButtonsAlignment), typeof(NumericBox), new FrameworkPropertyMetadata(ButtonsAlignment.Right, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));
			DefaultValueProperty = DependencyProperty.Register("DefaultValue", typeof(double?), typeof(NumericBox), new PropertyMetadata(null, OnDefaultValuePropertyChanged, CoerceDefaultValue));
			MinimumProperty = DependencyProperty.Register("Minimum", typeof(double), typeof(NumericBox), new FrameworkPropertyMetadata(double.MinValue, OnMinimumChanged));
			MaximumProperty = DependencyProperty.Register("Maximum", typeof(double), typeof(NumericBox), new FrameworkPropertyMetadata(double.MaxValue, OnMaximumChanged, CoerceMaximum));
			IntervalProperty = DependencyProperty.Register("Interval", typeof(double), typeof(NumericBox), new FrameworkPropertyMetadata(1.0, IntervalChanged));
			InterceptMouseWheelProperty = DependencyProperty.Register("InterceptMouseWheel", typeof(bool), typeof(NumericBox), new FrameworkPropertyMetadata(true));
			TrackMouseWheelWhenMouseOverProperty = DependencyProperty.Register("TrackMouseWheelWhenMouseOver", typeof(bool), typeof(NumericBox), new FrameworkPropertyMetadata(false));
			HideUpDownButtonsProperty = DependencyProperty.Register("HideUpDownButtons", typeof(bool), typeof(NumericBox), new PropertyMetadata(false));
			UpDownButtonsWidthProperty = DependencyProperty.Register("UpDownButtonsWidth", typeof(double), typeof(NumericBox), new PropertyMetadata(20.0));
			UpDownButtonsFocusableProperty = DependencyProperty.Register("UpDownButtonsFocusable", typeof(bool), typeof(NumericBox), new PropertyMetadata(BooleanBoxes.TrueBox));
			InterceptManualEnterProperty = DependencyProperty.Register("InterceptManualEnter", typeof(bool), typeof(NumericBox), new PropertyMetadata(true, InterceptManualEnterChangedCallback));
			ChangeValueOnTextChangedProperty = DependencyProperty.Register("ChangeValueOnTextChanged", typeof(bool), typeof(NumericBox), new PropertyMetadata(true));
			CultureProperty = DependencyProperty.Register("Culture", typeof(CultureInfo), typeof(NumericBox), new PropertyMetadata(null, delegate(DependencyObject o, DependencyPropertyChangedEventArgs e)
			{
				if (e.NewValue != e.OldValue)
				{
					NumericBox numericBox = (NumericBox)o;
					numericBox.regexNumber = null;
					numericBox.OnValueChanged(numericBox.Value, numericBox.Value);
				}
			}));
			NumericInputModeProperty = DependencyProperty.Register("NumericInputMode", typeof(NumericInput), typeof(NumericBox), new FrameworkPropertyMetadata(NumericInput.Decimal, OnNumericInputModeChanged));
			DecimalPointCorrectionProperty = DependencyProperty.Register("DecimalPointCorrection", typeof(DecimalPointCorrectionMode), typeof(NumericBox), new PropertyMetadata(DecimalPointCorrectionMode.Inherits));
			SnapToMultipleOfIntervalProperty = DependencyProperty.Register("SnapToMultipleOfInterval", typeof(bool), typeof(NumericBox), new PropertyMetadata(false, OnSnapToMultipleOfIntervalChanged));
			ParsingNumberStyleProperty = DependencyProperty.Register("ParsingNumberStyle", typeof(NumberStyles), typeof(NumericBox), new PropertyMetadata(NumberStyles.Any));
			RegexStringFormatHexadecimal = new Regex("^(?<complexHEX>.*{\\d\\s*:[Xx]\\d*}.*)?(?<simpleHEX>[Xx]\\d*)?$", RegexOptions.Compiled);
			RegexHexadecimal = new Regex("^([a-fA-F0-9]{1,2}\\s?)+$", RegexOptions.Compiled);
			RegexStringFormat = new Regex("\\{0\\s*(:(?<format>.*))?\\}", RegexOptions.Compiled);
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(NumericBox), new FrameworkPropertyMetadata(typeof(NumericBox)));
			Control.VerticalContentAlignmentProperty.OverrideMetadata(typeof(NumericBox), new FrameworkPropertyMetadata(VerticalAlignment.Center));
			Control.HorizontalContentAlignmentProperty.OverrideMetadata(typeof(NumericBox), new FrameworkPropertyMetadata(HorizontalAlignment.Right));
			EventManager.RegisterClassHandler(typeof(NumericBox), UIElement.GotFocusEvent, new RoutedEventHandler(OnGotFocus));
		}

		private static void OnGotFocus(object sender, RoutedEventArgs e)
		{
			if (e.Handled)
			{
				return;
			}
			NumericBox numericBox = (NumericBox)sender;
			if ((numericBox.InterceptManualEnter || numericBox.IsReadOnly) && numericBox.Focusable && e.OriginalSource == numericBox)
			{
				TraversalRequest request = new TraversalRequest(((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift) ? FocusNavigationDirection.Previous : FocusNavigationDirection.Next);
				UIElement uIElement = Keyboard.FocusedElement as UIElement;
				if (uIElement != null)
				{
					uIElement.MoveFocus(request);
				}
				else
				{
					numericBox.Focus();
				}
				e.Handled = true;
			}
		}

		public override void OnApplyTemplate()
		{
			base.OnApplyTemplate();
			_repeatUp = GetTemplateChild("PART_NumericUp") as RepeatButton;
			_repeatDown = GetTemplateChild("PART_NumericDown") as RepeatButton;
			_valueTextBox = GetTemplateChild("PART_TextBox") as TextBox;
			if (_repeatUp == null || _repeatDown == null || _valueTextBox == null)
			{
				throw new InvalidOperationException("You have missed to specify PART_NumericUp, PART_NumericDown or PART_TextBox in your template");
			}
			ToggleReadOnlyMode(IsReadOnly | !InterceptManualEnter);
			_repeatUp.Click += delegate
			{
				ChangeValueWithSpeedUp(true);
				if (!UpDownButtonsFocusable)
				{
					_manualChange = false;
					InternalSetText(Value);
				}
			};
			_repeatDown.Click += delegate
			{
				ChangeValueWithSpeedUp(false);
				if (!UpDownButtonsFocusable)
				{
					_manualChange = false;
					InternalSetText(Value);
				}
			};
			_repeatUp.PreviewMouseUp += delegate
			{
				ResetInternal();
			};
			_repeatDown.PreviewMouseUp += delegate
			{
				ResetInternal();
			};
			OnValueChanged(Value, Value);
			_scrollViewer = TryFindScrollViewer();
		}

		private void ToggleReadOnlyMode(bool isReadOnly)
		{
			if (_repeatUp != null && _repeatDown != null && _valueTextBox != null)
			{
				if (isReadOnly)
				{
					_valueTextBox.LostFocus -= OnTextBoxLostFocus;
					_valueTextBox.PreviewTextInput -= OnPreviewTextInput;
					_valueTextBox.PreviewKeyDown -= OnTextBoxKeyDown;
					_valueTextBox.TextChanged -= OnTextChanged;
					DataObject.RemovePastingHandler(_valueTextBox, OnValueTextBoxPaste);
				}
				else
				{
					_valueTextBox.LostFocus += OnTextBoxLostFocus;
					_valueTextBox.PreviewTextInput += OnPreviewTextInput;
					_valueTextBox.PreviewKeyDown += OnTextBoxKeyDown;
					_valueTextBox.TextChanged += OnTextChanged;
					DataObject.AddPastingHandler(_valueTextBox, OnValueTextBoxPaste);
				}
			}
		}

		public void SelectAll()
		{
			TextBox valueTextBox = _valueTextBox;
			if (valueTextBox != null)
			{
				valueTextBox.SelectAll();
			}
		}

		protected virtual void OnDelayChanged(int oldDelay, int newDelay)
		{
			if (oldDelay != newDelay)
			{
				if (_repeatDown != null)
				{
					_repeatDown.Delay = newDelay;
				}
				if (_repeatUp != null)
				{
					_repeatUp.Delay = newDelay;
				}
			}
		}

		protected virtual void OnMaximumChanged(double oldMaximum, double newMaximum)
		{
		}

		protected virtual void OnMinimumChanged(double oldMinimum, double newMinimum)
		{
		}

		protected override void OnPreviewKeyDown(KeyEventArgs e)
		{
			base.OnPreviewKeyDown(e);
			if (!InterceptArrowKeys)
			{
				return;
			}
			if (e.Key == Key.Return)
			{
				if (!ChangeValueOnTextChanged)
				{
					ChangeValueFromTextInput(e.OriginalSource as TextBox);
				}
			}
			else if (e.Key == Key.Up)
			{
				ChangeValueWithSpeedUp(true);
				e.Handled = true;
			}
			else if (e.Key == Key.Down)
			{
				ChangeValueWithSpeedUp(false);
				e.Handled = true;
			}
			if (e.Handled)
			{
				_manualChange = false;
				InternalSetText(Value);
			}
		}

		protected override void OnPreviewKeyUp(KeyEventArgs e)
		{
			base.OnPreviewKeyUp(e);
			if (e.Key == Key.Down || e.Key == Key.Up)
			{
				ResetInternal();
			}
		}

		protected override void OnPreviewMouseWheel(MouseWheelEventArgs e)
		{
			base.OnPreviewMouseWheel(e);
			if (InterceptMouseWheel && (base.IsFocused || _valueTextBox.IsFocused || TrackMouseWheelWhenMouseOver))
			{
				bool addInterval = e.Delta > 0;
				_manualChange = false;
				ChangeValueInternal(addInterval);
			}
			if (_scrollViewer != null && _handlesMouseWheelScrolling.Value != null)
			{
				if (TrackMouseWheelWhenMouseOver)
				{
					_handlesMouseWheelScrolling.Value.SetValue(_scrollViewer, true, null);
				}
				else if (InterceptMouseWheel)
				{
					_handlesMouseWheelScrolling.Value.SetValue(_scrollViewer, _valueTextBox.IsFocused, null);
				}
				else
				{
					_handlesMouseWheelScrolling.Value.SetValue(_scrollViewer, true, null);
				}
			}
		}

		protected void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
		{
			TextBox textBox = (TextBox)sender;
			string text = textBox.Text.Remove(textBox.SelectionStart, textBox.SelectionLength).Insert(textBox.CaretIndex, e.Text);
			double convertedValue;
			e.Handled = !ValidateText(text, out convertedValue);
			_manualChange = true;
		}

		protected virtual void OnSpeedupChanged(bool oldSpeedup, bool newSpeedup)
		{
		}

		protected virtual void OnValueChanged(double? oldValue, double? newValue)
		{
			if (!_manualChange)
			{
				if (!newValue.HasValue)
				{
					if (_valueTextBox != null)
					{
						_valueTextBox.Text = null;
					}
					if (oldValue != newValue)
					{
						RaiseEvent(new RoutedPropertyChangedEventArgs<double?>(oldValue, newValue, ValueChangedEvent));
					}
					return;
				}
				RepeatButton repeatUp = _repeatUp;
				if (repeatUp != null && !repeatUp.IsEnabled)
				{
					_repeatUp.IsEnabled = true;
				}
				repeatUp = _repeatDown;
				if (repeatUp != null && !repeatUp.IsEnabled)
				{
					_repeatDown.IsEnabled = true;
				}
				if (newValue <= Minimum)
				{
					if (_repeatDown != null)
					{
						_repeatDown.IsEnabled = false;
					}
					ResetInternal();
					if (base.IsLoaded)
					{
						RaiseEvent(new RoutedEventArgs(MinimumReachedEvent));
					}
				}
				if (newValue >= Maximum)
				{
					if (_repeatUp != null)
					{
						_repeatUp.IsEnabled = false;
					}
					ResetInternal();
					if (base.IsLoaded)
					{
						RaiseEvent(new RoutedEventArgs(MaximumReachedEvent));
					}
				}
				if (_valueTextBox != null)
				{
					InternalSetText(newValue);
				}
			}
			if (oldValue != newValue)
			{
				RaiseEvent(new RoutedPropertyChangedEventArgs<double?>(oldValue, newValue, ValueChangedEvent));
			}
		}

		private static object CoerceMaximum(DependencyObject d, object value)
		{
			double minimum = ((NumericBox)d).Minimum;
			double num = (double)value;
			return (num < minimum) ? minimum : num;
		}

		private static object CoerceStringFormat(DependencyObject d, object basevalue)
		{
			return basevalue ?? string.Empty;
		}

		private static object CoerceValue(DependencyObject d, object value)
		{
			if (value == null)
			{
				return null;
			}
			NumericBox numericBox = (NumericBox)d;
			double num = ((double?)value).Value;
			if (!numericBox.NumericInputMode.HasFlag(NumericInput.Decimal))
			{
				num = Math.Truncate(num);
			}
			if (num < numericBox.Minimum)
			{
				return numericBox.Minimum;
			}
			if (num > numericBox.Maximum)
			{
				return numericBox.Maximum;
			}
			return num;
		}

		private static void IntervalChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			NumericBox numericBox = (NumericBox)d;
			numericBox.ResetInternal();
		}

		private static void OnDelayChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			NumericBox numericBox = (NumericBox)d;
			numericBox.RaiseChangeDelay();
			numericBox.OnDelayChanged((int)e.OldValue, (int)e.NewValue);
		}

		private static void OnMaximumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			NumericBox numericBox = (NumericBox)d;
			numericBox.CoerceValue(ValueProperty);
			numericBox.OnMaximumChanged((double)e.OldValue, (double)e.NewValue);
			numericBox.EnableDisableUpDown();
		}

		private static void OnMinimumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			NumericBox numericBox = (NumericBox)d;
			numericBox.CoerceValue(MaximumProperty);
			numericBox.CoerceValue(ValueProperty);
			numericBox.OnMinimumChanged((double)e.OldValue, (double)e.NewValue);
			numericBox.EnableDisableUpDown();
		}

		private static void OnSpeedupChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			NumericBox numericBox = (NumericBox)d;
			numericBox.OnSpeedupChanged((bool)e.OldValue, (bool)e.NewValue);
		}

		private static void OnStringFormatChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			NumericBox numericBox = (NumericBox)d;
			if (numericBox._valueTextBox != null && numericBox.Value.HasValue)
			{
				numericBox.InternalSetText(numericBox.Value);
			}
			string text = (string)e.NewValue;
			if (!numericBox.NumericInputMode.HasFlag(NumericInput.Decimal) && !string.IsNullOrEmpty(text) && RegexStringFormatHexadecimal.IsMatch(text))
			{
				numericBox.SetCurrentValue(NumericInputModeProperty, numericBox.NumericInputMode | NumericInput.Decimal);
			}
		}

		private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			NumericBox numericBox = (NumericBox)d;
			numericBox.OnValueChanged((double?)e.OldValue, (double?)e.NewValue);
		}

		private static void OnHasDecimalsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			NumericBox numericBox = (NumericBox)d;
			if (e.NewValue != e.OldValue && e.NewValue is bool && numericBox.Value.HasValue)
			{
				bool flag = (bool)e.NewValue;
				NumericInput numericInputMode = numericBox.NumericInputMode;
				if (!flag)
				{
					numericBox.Value = Math.Truncate(numericBox.Value.GetValueOrDefault());
					numericInputMode &= ~NumericInput.Decimal;
				}
				else
				{
					numericInputMode |= NumericInput.Decimal;
				}
				numericBox.SetCurrentValue(NumericInputModeProperty, numericInputMode);
			}
		}

		private static void OnNumericInputModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			NumericBox numericBox = (NumericBox)d;
			if (e.NewValue != e.OldValue && e.NewValue is NumericInput && numericBox.Value.HasValue)
			{
				NumericInput numericInput = (NumericInput)e.NewValue;
				if (!numericInput.HasFlag(NumericInput.Decimal))
				{
					numericBox.Value = Math.Truncate(numericBox.Value.GetValueOrDefault());
				}
			}
		}

		private static void OnSnapToMultipleOfIntervalChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			NumericBox numericBox = (NumericBox)d;
			double valueOrDefault = numericBox.Value.GetValueOrDefault();
			if ((bool)e.NewValue && Math.Abs(numericBox.Interval) > 0.0)
			{
				numericBox.Value = Math.Round(valueOrDefault / numericBox.Interval) * numericBox.Interval;
			}
		}

		private static bool ValidateDelay(object value)
		{
			return Convert.ToInt32(value) >= 0;
		}

		private void InternalSetText(double? newValue)
		{
			if (!newValue.HasValue)
			{
				if (_valueTextBox != null)
				{
					_valueTextBox.Text = null;
				}
				return;
			}
			if (_valueTextBox != null)
			{
				_valueTextBox.Text = FormattedValueString(newValue.Value, StringFormat, SpecificCultureInfo);
			}
			if ((bool)GetValue(TextFieldAssist.IsMonitoringProperty))
			{
				TextBox valueTextBox = _valueTextBox;
				int? obj;
				if (valueTextBox == null)
				{
					obj = null;
				}
				else
				{
					string text = valueTextBox.Text;
					obj = ((text != null) ? new int?(text.Length) : null);
				}
				int? num = obj;
				int valueOrDefault = num.GetValueOrDefault();
				SetValue(TextFieldAssist.TextLengthProperty, valueOrDefault);
			}
		}

		private static string FormattedValueString(double newValue, string format, CultureInfo culture)
		{
			format = format.Replace("{}", string.Empty);
			if (!string.IsNullOrWhiteSpace(format))
			{
				string output;
				if (TryFormatHexadecimal(newValue, format, culture, out output))
				{
					return output;
				}
				Match match = RegexStringFormat.Match(format);
				if (match.Success)
				{
					return string.Format(culture, format, newValue);
				}
				return newValue.ToString(format, culture);
			}
			return newValue.ToString(culture);
		}

		private static double FormattedValue(double newValue, string format, CultureInfo culture)
		{
			format = format.Replace("{}", string.Empty);
			string output;
			if (!string.IsNullOrWhiteSpace(format) && !TryFormatHexadecimal(newValue, format, culture, out output))
			{
				Match match = RegexStringFormat.Match(format);
				if (match.Success)
				{
					return ConvertStringFormatValue(newValue, match.Groups["format"].Value);
				}
				return ConvertStringFormatValue(newValue, format);
			}
			return newValue;
		}

		private static double ConvertStringFormatValue(double value, string format)
		{
			if (format.ToUpperInvariant().Contains("P") || format.Contains("%"))
			{
				value /= 100.0;
			}
			else if (format.Contains("‰"))
			{
				value /= 1000.0;
			}
			return value;
		}

		private static bool TryFormatHexadecimal(double? newValue, string format, CultureInfo culture, out string output)
		{
			Match match = RegexStringFormatHexadecimal.Match(format);
			if (match.Success)
			{
				if (match.Groups["simpleHEX"].Success)
				{
					output = ((int)newValue.Value).ToString(match.Groups["simpleHEX"].Value, culture);
					return true;
				}
				if (match.Groups["complexHEX"].Success)
				{
					output = string.Format(culture, match.Groups["complexHEX"].Value, (int)newValue.Value);
					return true;
				}
			}
			output = null;
			return false;
		}

		private ScrollViewer TryFindScrollViewer()
		{
			_valueTextBox.ApplyTemplate();
			ScrollViewer scrollViewer = _valueTextBox.Template.FindName("PART_ContentHost", _valueTextBox) as ScrollViewer;
			if (scrollViewer != null)
			{
				_handlesMouseWheelScrolling = new Lazy<PropertyInfo>(() => _scrollViewer.GetType().GetProperties(BindingFlags.Instance | BindingFlags.NonPublic).SingleOrDefault((PropertyInfo i) => i.Name == "HandlesMouseWheelScrolling"));
			}
			return scrollViewer;
		}

		private void ChangeValueWithSpeedUp(bool toPositive)
		{
			if (IsReadOnly)
			{
				return;
			}
			double num = (toPositive ? 1 : (-1));
			if (Speedup)
			{
				double num2 = Interval * _internalLargeChange;
				if ((_intervalValueSinceReset += Interval * _internalIntervalMultiplierForCalculation) > num2)
				{
					_internalLargeChange *= 10.0;
					_internalIntervalMultiplierForCalculation *= 10.0;
				}
				ChangeValueInternal(num * _internalIntervalMultiplierForCalculation);
			}
			else
			{
				ChangeValueInternal(num * Interval);
			}
		}

		private void ChangeValueInternal(bool addInterval)
		{
			ChangeValueInternal(addInterval ? Interval : (0.0 - Interval));
		}

		private void ChangeValueInternal(double interval)
		{
			if (IsReadOnly)
			{
				return;
			}
			NumericBoxChangedRoutedEventArgs numericBoxChangedRoutedEventArgs = ((interval > 0.0) ? new NumericBoxChangedRoutedEventArgs(ValueIncrementedEvent, interval) : new NumericBoxChangedRoutedEventArgs(ValueDecrementedEvent, interval));
			RaiseEvent(numericBoxChangedRoutedEventArgs);
			if (!numericBoxChangedRoutedEventArgs.Handled)
			{
				ChangeValueBy(numericBoxChangedRoutedEventArgs.Interval);
				if (_valueTextBox != null)
				{
					_valueTextBox.CaretIndex = _valueTextBox.Text.Length;
				}
			}
		}

		private void ChangeValueBy(double difference)
		{
			double valueTo = Value.GetValueOrDefault() + difference;
			SetValueTo(valueTo);
		}

		private void SetValueTo(double newValue)
		{
			if (SnapToMultipleOfInterval && Math.Abs(Interval) > 0.0)
			{
				newValue = Math.Round(newValue / Interval) * Interval;
			}
			if (newValue > Maximum)
			{
				newValue = Maximum;
			}
			else if (newValue < Minimum)
			{
				newValue = Minimum;
			}
			SetCurrentValue(ValueProperty, CoerceValue(this, newValue));
		}

		private void EnableDisableDown()
		{
			if (_repeatDown != null)
			{
				_repeatDown.IsEnabled = !Value.HasValue || Value > Minimum;
			}
		}

		private void EnableDisableUp()
		{
			if (_repeatUp != null)
			{
				_repeatUp.IsEnabled = !Value.HasValue || Value < Maximum;
			}
		}

		private void EnableDisableUpDown()
		{
			EnableDisableUp();
			EnableDisableDown();
		}

		private void OnTextBoxKeyDown(object sender, KeyEventArgs e)
		{
			bool manualChange = _manualChange;
			bool flag = manualChange;
			if (!flag)
			{
				bool flag2;
				switch (e.Key)
				{
				case Key.Back:
				case Key.Delete:
				case Key.Decimal:
				case Key.OemComma:
				case Key.OemPeriod:
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			_manualChange = flag;
			if (e.Key == Key.Decimal && DecimalPointCorrection != 0)
			{
				e.Handled = true;
				TextBoxBase textBox = (TextBoxBase)sender;
				DecimalPointCorrectionMode decimalPointCorrection = DecimalPointCorrection;
				CultureInfo specificCultureInfo = SpecificCultureInfo;
				SimulateDecimalPointKeyPress(textBox, decimalPointCorrection, specificCultureInfo);
			}
		}

		private static async void SimulateDecimalPointKeyPress(TextBoxBase textBox, DecimalPointCorrectionMode mode, CultureInfo culture)
		{
			string replace;
			switch (mode)
			{
			case DecimalPointCorrectionMode.Number:
				replace = culture.NumberFormat.NumberDecimalSeparator;
				break;
			case DecimalPointCorrectionMode.Currency:
				replace = culture.NumberFormat.CurrencyDecimalSeparator;
				break;
			case DecimalPointCorrectionMode.Percent:
				replace = culture.NumberFormat.PercentDecimalSeparator;
				break;
			default:
				replace = null;
				break;
			}
			if (!string.IsNullOrEmpty(replace))
			{
				TextComposition tc = new TextComposition(InputManager.Current, textBox, replace);
				TextCompositionManager.StartComposition(tc);
			}
			await Task.FromResult(true);
		}

		private void OnTextBoxLostFocus(object sender, RoutedEventArgs e)
		{
			ChangeValueFromTextInput(sender as TextBox);
		}

		private void ChangeValueFromTextInput(TextBox textBox)
		{
			if (textBox == null || !InterceptManualEnter)
			{
				return;
			}
			if (_manualChange)
			{
				_manualChange = false;
				double convertedValue;
				if (ValidateText(textBox.Text, out convertedValue))
				{
					convertedValue = FormattedValue(convertedValue, StringFormat, SpecificCultureInfo);
					SetValueTo(convertedValue);
				}
				else if (DefaultValue.HasValue)
				{
					SetValueTo(DefaultValue.Value);
				}
			}
			OnValueChanged(Value, Value);
		}

		private void OnTextChanged(object sender, TextChangedEventArgs e)
		{
			if (!ChangeValueOnTextChanged)
			{
				return;
			}
			double convertedValue;
			if (string.IsNullOrEmpty(((TextBox)sender).Text))
			{
				if (DefaultValue.HasValue)
				{
					SetValueTo(DefaultValue.Value);
					if (!_manualChange)
					{
						InternalSetText(DefaultValue.Value);
					}
				}
				else
				{
					SetCurrentValue(ValueProperty, null);
				}
			}
			else if ((_manualChange || e.UndoAction == UndoAction.Undo || e.UndoAction == UndoAction.Redo) && ValidateText(((TextBox)sender).Text, out convertedValue))
			{
				convertedValue = FormattedValue(convertedValue, StringFormat, SpecificCultureInfo);
				SetValueTo(convertedValue);
			}
		}

		private void OnValueTextBoxPaste(object sender, DataObjectPastingEventArgs e)
		{
			TextBox textBox = (TextBox)sender;
			string text = textBox.Text;
			if (!e.SourceDataObject.GetDataPresent(DataFormats.Text, true))
			{
				e.CancelCommand();
				return;
			}
			string text2 = e.SourceDataObject.GetData(DataFormats.Text) as string;
			string text3 = text.Substring(0, textBox.SelectionStart) + text2 + text.Substring(textBox.SelectionStart + textBox.SelectionLength);
			double convertedValue;
			if (!ValidateText(text3, out convertedValue))
			{
				e.CancelCommand();
			}
			else
			{
				_manualChange = true;
			}
		}

		private void RaiseChangeDelay()
		{
			RaiseEvent(new RoutedEventArgs(DelayChangedEvent));
		}

		private void ResetInternal()
		{
			if (!IsReadOnly)
			{
				_internalLargeChange = 100.0 * Interval;
				_internalIntervalMultiplierForCalculation = Interval;
				_intervalValueSinceReset = 0.0;
			}
		}

		private bool ValidateText(string text, out double convertedValue)
		{
			convertedValue = 0.0;
			if (text == SpecificCultureInfo.NumberFormat.PositiveSign || text == SpecificCultureInfo.NumberFormat.NegativeSign)
			{
				return true;
			}
			if (text.Count((char c) => c == SpecificCultureInfo.NumberFormat.PositiveSign[0]) > 1 || text.Count((char c) => c == SpecificCultureInfo.NumberFormat.NegativeSign[0]) > 1 || text.Count((char c) => c == SpecificCultureInfo.NumberFormat.NumberGroupSeparator[0]) > 1)
			{
				return false;
			}
			bool flag = NumericInputMode == NumericInput.Numbers || ParsingNumberStyle.HasFlag(NumberStyles.AllowHexSpecifier) || ParsingNumberStyle == NumberStyles.HexNumber || ParsingNumberStyle == NumberStyles.Integer || ParsingNumberStyle == NumberStyles.Number;
			bool isHex = NumericInputMode == NumericInput.Numbers || ParsingNumberStyle.HasFlag(NumberStyles.AllowHexSpecifier) || ParsingNumberStyle == NumberStyles.HexNumber;
			text = TryGetNumberFromText(text, isHex);
			if (flag)
			{
				return ConvertNumber(text, out convertedValue);
			}
			if (text == SpecificCultureInfo.NumberFormat.NumberDecimalSeparator || text == SpecificCultureInfo.NumberFormat.CurrencyDecimalSeparator || text == SpecificCultureInfo.NumberFormat.PercentDecimalSeparator)
			{
				return true;
			}
			if (!double.TryParse(text, ParsingNumberStyle, SpecificCultureInfo, out convertedValue))
			{
				return false;
			}
			return true;
		}

		private bool ConvertNumber(string text, out double convertedValue)
		{
			if (text.Any((char c) => c == SpecificCultureInfo.NumberFormat.NumberDecimalSeparator[0] || c == SpecificCultureInfo.NumberFormat.PercentDecimalSeparator[0] || c == SpecificCultureInfo.NumberFormat.CurrencyDecimalSeparator[0]))
			{
				convertedValue = 0.0;
				return false;
			}
			long result;
			if (!long.TryParse(text, ParsingNumberStyle, SpecificCultureInfo, out result))
			{
				convertedValue = result;
				return false;
			}
			convertedValue = result;
			return true;
		}

		private string TryGetNumberFromText(string text, bool isHex)
		{
			if (isHex)
			{
				MatchCollection matchCollection = RegexHexadecimal.Matches(text);
				return (matchCollection.Count > 0) ? matchCollection[0].Value : text;
			}
			if (regexNumber == null)
			{
				regexNumber = new Regex("[-+]?(?<![0-9][<DecimalSeparator><GroupSeparator>])[<DecimalSeparator><GroupSeparator>]?[0-9]+(?:[<DecimalSeparator><GroupSeparator>\\s][0-9]+)*[<DecimalSeparator><GroupSeparator>]?[0-9]?(?:[eE][-+]?[0-9]+)?(?!\\.[0-9])".Replace("<DecimalSeparator>", SpecificCultureInfo.NumberFormat.NumberDecimalSeparator).Replace("<GroupSeparator>", SpecificCultureInfo.NumberFormat.NumberGroupSeparator), RegexOptions.Compiled);
			}
			MatchCollection matchCollection2 = regexNumber.Matches(text);
			return (matchCollection2.Count > 0) ? matchCollection2[0].Value : text;
		}
	}
}
