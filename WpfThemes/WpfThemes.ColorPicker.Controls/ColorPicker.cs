using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using WpfThemes.ColorPicker.Core.Utilities;
using WpfThemes.ColorPicker.Models;

namespace WpfThemes.ColorPicker.Controls
{
	[TemplatePart(Name = "PART_AvailableColors", Type = typeof(ListBox))]
	[TemplatePart(Name = "PART_StandardColors", Type = typeof(ListBox))]
	[TemplatePart(Name = "PART_RecentColors", Type = typeof(ListBox))]
	[TemplatePart(Name = "PART_ColorPickerToggleButton", Type = typeof(ToggleButton))]
	[TemplatePart(Name = "PART_ColorPickerPalettePopup", Type = typeof(Popup))]
	[TemplatePart(Name = "PART_OkButton", Type = typeof(Button))]
	public class ColorPicker : Control
	{
		private const string PART_AvailableColors = "PART_AvailableColors";

		private const string PART_StandardColors = "PART_StandardColors";

		private const string PART_RecentColors = "PART_RecentColors";

		private const string PART_ColorPickerToggleButton = "PART_ColorPickerToggleButton";

		private const string PART_ColorPickerPalettePopup = "PART_ColorPickerPalettePopup";

		private const string PART_OkButton = "PART_OkButton";

		private static readonly Color SelectedDefaultColor;

		private ListBox _availableColors;

		private ListBox _standardColors;

		private ListBox _recentColors;

		private ToggleButton _toggleButton;

		private Popup _popup;

		private Button _okButton;

		private bool _selectionChanged;

		public static readonly DependencyProperty AvailableColorsProperty;

		public static readonly DependencyProperty AvailableColorsSortingModeProperty;

		public static readonly DependencyProperty ButtonStyleProperty;

		public static readonly DependencyProperty DisplayColorAndNameProperty;

		[Obsolete("Not used")]
		public static readonly DependencyProperty ColorModeProperty;

		public static readonly DependencyProperty IsOpenProperty;

		public static readonly DependencyProperty RecentColorsProperty;

		public static readonly DependencyProperty SelectedColorProperty;

		public static readonly DependencyProperty SelectedColorTextProperty;

		[Obsolete("Button removed")]
		public static readonly DependencyProperty ShowAdvancedButtonProperty;

		[Obsolete("Always shown")]
		public static readonly DependencyProperty ShowAvailableColorsProperty;

		[Obsolete("Always shown")]
		public static readonly DependencyProperty ShowRecentColorsProperty;

		[Obsolete("Always shown")]
		public static readonly DependencyProperty ShowStandardColorsProperty;

		public static readonly DependencyProperty ShowDropDownButtonProperty;

		public static readonly DependencyProperty StandardColorsProperty;

		public static readonly DependencyProperty UsingAlphaChannelProperty;

		public static readonly RoutedEvent SelectedColorChangedEvent;

		public ObservableCollection<ColorItem> AvailableColors
		{
			get
			{
				return (ObservableCollection<ColorItem>)GetValue(AvailableColorsProperty);
			}
			set
			{
				SetValue(AvailableColorsProperty, value);
			}
		}

		public ColorSortingMode AvailableColorsSortingMode
		{
			get
			{
				return (ColorSortingMode)GetValue(AvailableColorsSortingModeProperty);
			}
			set
			{
				SetValue(AvailableColorsSortingModeProperty, value);
			}
		}

		public Style ButtonStyle
		{
			get
			{
				return (Style)GetValue(ButtonStyleProperty);
			}
			set
			{
				SetValue(ButtonStyleProperty, value);
			}
		}

		public bool DisplayColorAndName
		{
			get
			{
				return (bool)GetValue(DisplayColorAndNameProperty);
			}
			set
			{
				SetValue(DisplayColorAndNameProperty, value);
			}
		}

		[Obsolete("Not used")]
		public ColorMode ColorMode
		{
			get
			{
				return (ColorMode)GetValue(ColorModeProperty);
			}
			set
			{
				SetValue(ColorModeProperty, value);
			}
		}

		public bool IsOpen
		{
			get
			{
				return (bool)GetValue(IsOpenProperty);
			}
			set
			{
				SetValue(IsOpenProperty, value);
			}
		}

		public ObservableCollection<ColorItem> RecentColors
		{
			get
			{
				return (ObservableCollection<ColorItem>)GetValue(RecentColorsProperty);
			}
			set
			{
				SetValue(RecentColorsProperty, value);
			}
		}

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

		public string SelectedColorText
		{
			get
			{
				return (string)GetValue(SelectedColorTextProperty);
			}
			protected set
			{
				SetValue(SelectedColorTextProperty, value);
			}
		}

		[Obsolete("Button removed")]
		public bool ShowAdvancedButton
		{
			get
			{
				return (bool)GetValue(ShowAdvancedButtonProperty);
			}
			set
			{
				SetValue(ShowAdvancedButtonProperty, value);
			}
		}

		[Obsolete("Always shown")]
		public bool ShowAvailableColors
		{
			get
			{
				return (bool)GetValue(ShowAvailableColorsProperty);
			}
			set
			{
				SetValue(ShowAvailableColorsProperty, value);
			}
		}

		[Obsolete("Always shown")]
		public bool ShowRecentColors
		{
			get
			{
				return (bool)GetValue(ShowRecentColorsProperty);
			}
			set
			{
				SetValue(ShowRecentColorsProperty, value);
			}
		}

		[Obsolete("Always shown")]
		public bool ShowStandardColors
		{
			get
			{
				return (bool)GetValue(ShowStandardColorsProperty);
			}
			set
			{
				SetValue(ShowStandardColorsProperty, value);
			}
		}

		public bool ShowDropDownButton
		{
			get
			{
				return (bool)GetValue(ShowDropDownButtonProperty);
			}
			set
			{
				SetValue(ShowDropDownButtonProperty, value);
			}
		}

		public ObservableCollection<ColorItem> StandardColors
		{
			get
			{
				return (ObservableCollection<ColorItem>)GetValue(StandardColorsProperty);
			}
			set
			{
				SetValue(StandardColorsProperty, value);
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

		[EditorBrowsable(EditorBrowsableState.Never)]
		public ICommand CopyToClipboardCommand
		{
			get
			{
				return new RelayCommand(delegate
				{
					try
					{
						Clipboard.Clear();
						CopyToClipboard(SelectedColor.ToString());
					}
					catch (Exception ex)
					{
						MessageBox.Show(ex.Message);
					}
				}, (object _) => SelectedColor.HasValue);
			}
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public ICommand PasteFromClipboardCommand
		{
			get
			{
				return new RelayCommand(delegate
				{
					try
					{
						SelectedColor = (Color)ColorConverter.ConvertFromString(GetFromClipboard());
					}
					catch (Exception ex)
					{
						MessageBox.Show(ex.Message);
					}
				}, (object _) => Clipboard.ContainsText() && IsColorString(GetFromClipboard()));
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

		private static void OnAvailableColorsSortingModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ColorPicker colorPicker = (ColorPicker)d;
			if (colorPicker != null)
			{
				colorPicker.OnAvailableColorsSortingModeChanged();
			}
		}

		private void OnAvailableColorsSortingModeChanged()
		{
			ListCollectionView listCollectionView = (ListCollectionView)CollectionViewSource.GetDefaultView(AvailableColors);
			if (listCollectionView != null)
			{
				listCollectionView.CustomSort = ((AvailableColorsSortingMode == ColorSortingMode.HueSaturationBrightness) ? new ColorSorter() : null);
			}
		}

		private static void OnSelectedColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ColorPicker colorPicker = (ColorPicker)d;
			if (colorPicker == null)
			{
				return;
			}
			colorPicker.OnSelectedColorChanged((Color?)e.OldValue, (Color?)e.NewValue);
			if (colorPicker.SelectedColor.HasValue)
			{
				if (colorPicker._availableColors != null)
				{
					colorPicker._availableColors.SelectedIndex = -1;
				}
				if (colorPicker._standardColors != null)
				{
					colorPicker._standardColors.SelectedIndex = -1;
				}
				ListBox recentColors = colorPicker._recentColors;
				if (recentColors != null && recentColors.SelectedIndex > -1)
				{
					ColorItem colorItem = (ColorItem)colorPicker._recentColors.SelectedItem;
					colorItem.Color = colorPicker.SelectedColor.Value;
					colorItem.Name = colorItem.Color.Value.GetColorName();
				}
			}
		}

		private void OnSelectedColorChanged(Color? oldValue, Color? newValue)
		{
			SelectedColorText = GetFormatedColorString(newValue);
			RoutedPropertyChangedEventArgs<Color?> routedPropertyChangedEventArgs = new RoutedPropertyChangedEventArgs<Color?>(oldValue, newValue);
			routedPropertyChangedEventArgs.RoutedEvent = SelectedColorChangedEvent;
			RaiseEvent(routedPropertyChangedEventArgs);
		}

		private static void OnUsingAlphaChannelPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			ColorPicker colorPicker = (ColorPicker)d;
			if (colorPicker != null)
			{
				colorPicker.OnUsingAlphaChannelChanged();
			}
		}

		private void OnUsingAlphaChannelChanged()
		{
			SelectedColorText = GetFormatedColorString(SelectedColor);
		}

		static ColorPicker()
		{
			SelectedDefaultColor = Color.FromArgb(byte.MaxValue, byte.MaxValue, 0, 0);
			AvailableColorsProperty = DependencyProperty.Register("AvailableColors", typeof(ObservableCollection<ColorItem>), typeof(ColorPicker), new UIPropertyMetadata(CreateAvailableColors()));
			AvailableColorsSortingModeProperty = DependencyProperty.Register("AvailableColorsSortingMode", typeof(ColorSortingMode), typeof(ColorPicker), new UIPropertyMetadata(ColorSortingMode.Alphabetical, OnAvailableColorsSortingModeChanged));
			ButtonStyleProperty = DependencyProperty.Register("ButtonStyle", typeof(Style), typeof(ColorPicker));
			DisplayColorAndNameProperty = DependencyProperty.Register("DisplayColorAndName", typeof(bool), typeof(ColorPicker), new UIPropertyMetadata(false));
			ColorModeProperty = DependencyProperty.Register("ColorMode", typeof(ColorMode), typeof(ColorPicker), new UIPropertyMetadata(ColorMode.ColorPalette));
			IsOpenProperty = DependencyProperty.Register("IsOpen", typeof(bool), typeof(ColorPicker), new UIPropertyMetadata(false));
			RecentColorsProperty = DependencyProperty.Register("RecentColors", typeof(ObservableCollection<ColorItem>), typeof(ColorPicker), new UIPropertyMetadata(null));
			SelectedColorProperty = DependencyProperty.Register("SelectedColor", typeof(Color?), typeof(ColorPicker), new FrameworkPropertyMetadata(SelectedDefaultColor, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedColorPropertyChanged));
			SelectedColorTextProperty = DependencyProperty.Register("SelectedColorText", typeof(string), typeof(ColorPicker), new UIPropertyMetadata("#FF0000"));
			ShowAdvancedButtonProperty = DependencyProperty.Register("ShowAdvancedButton", typeof(bool), typeof(ColorPicker), new UIPropertyMetadata(true));
			ShowAvailableColorsProperty = DependencyProperty.Register("ShowAvailableColors", typeof(bool), typeof(ColorPicker), new UIPropertyMetadata(true));
			ShowRecentColorsProperty = DependencyProperty.Register("ShowRecentColors", typeof(bool), typeof(ColorPicker), new UIPropertyMetadata(true));
			ShowStandardColorsProperty = DependencyProperty.Register("ShowStandardColors", typeof(bool), typeof(ColorPicker), new UIPropertyMetadata(true));
			ShowDropDownButtonProperty = DependencyProperty.Register("ShowDropDownButton", typeof(bool), typeof(ColorPicker), new UIPropertyMetadata(true));
			StandardColorsProperty = DependencyProperty.Register("StandardColors", typeof(ObservableCollection<ColorItem>), typeof(ColorPicker), new UIPropertyMetadata(CreateStandardColors()));
			UsingAlphaChannelProperty = DependencyProperty.Register("UsingAlphaChannel", typeof(bool), typeof(ColorPicker), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnUsingAlphaChannelPropertyChanged));
			SelectedColorChangedEvent = EventManager.RegisterRoutedEvent("SelectedColorChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<Color?>), typeof(ColorPicker));
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ColorPicker), new FrameworkPropertyMetadata(typeof(ColorPicker)));
		}

		public ColorPicker()
		{
			RecentColors = new ObservableCollection<ColorItem>();
			Keyboard.AddKeyDownHandler(this, OnKeyDown);
			Mouse.AddPreviewMouseDownOutsideCapturedElementHandler(this, OnMouseDownOutsideCapturedElement);
		}

		public override void OnApplyTemplate()
		{
			base.OnApplyTemplate();
			if (_availableColors != null)
			{
				_availableColors.SelectionChanged -= AvailableColor_SelectionChanged;
			}
			_availableColors = GetTemplateChild("PART_AvailableColors") as ListBox;
			if (_availableColors != null)
			{
				_availableColors.SelectionChanged += AvailableColor_SelectionChanged;
			}
			if (_standardColors != null)
			{
				_standardColors.SelectionChanged -= StandardColor_SelectionChanged;
			}
			_standardColors = GetTemplateChild("PART_StandardColors") as ListBox;
			if (_standardColors != null)
			{
				_standardColors.SelectionChanged += StandardColor_SelectionChanged;
			}
			if (_recentColors != null)
			{
				_recentColors.SelectionChanged -= RecentColor_SelectionChanged;
			}
			_recentColors = GetTemplateChild("PART_RecentColors") as ListBox;
			if (_recentColors != null)
			{
				_recentColors.SelectionChanged += RecentColor_SelectionChanged;
			}
			if (_popup != null)
			{
				_popup.Opened -= Popup_Opened;
			}
			_popup = GetTemplateChild("PART_ColorPickerPalettePopup") as Popup;
			if (_popup != null)
			{
				_popup.Opened += Popup_Opened;
			}
			_toggleButton = base.Template.FindName("PART_ColorPickerToggleButton", this) as ToggleButton;
			_okButton = (Button)GetTemplateChild("PART_OkButton");
			_okButton.Click += OkButtonOnClick;
		}

		protected override void OnMouseUp(MouseButtonEventArgs e)
		{
			base.OnMouseUp(e);
			if (_selectionChanged)
			{
				CloseColorPicker(true);
				_selectionChanged = false;
			}
		}

		private void OnKeyDown(object sender, KeyEventArgs e)
		{
			if (!IsOpen)
			{
				if (KeyboardUtilities.IsKeyModifyingPopupState(e))
				{
					IsOpen = true;
					e.Handled = true;
				}
			}
			else if (KeyboardUtilities.IsKeyModifyingPopupState(e))
			{
				CloseColorPicker(true);
				e.Handled = true;
			}
			else if (e.Key == Key.Escape)
			{
				CloseColorPicker(true);
				e.Handled = true;
			}
		}

		private void OnMouseDownOutsideCapturedElement(object sender, MouseButtonEventArgs e)
		{
			CloseColorPicker(true);
		}

		private void AvailableColor_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (e.AddedItems.Count > 0)
			{
				_recentColors.SelectedIndex = -1;
				_standardColors.SelectedIndex = -1;
				ColorItem colorItem = (ColorItem)e.AddedItems[0];
				SelectedColor = colorItem.Color;
				UpdateRecentColors(colorItem);
			}
		}

		private void StandardColor_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (e.AddedItems.Count > 0)
			{
				_recentColors.SelectedIndex = -1;
				_availableColors.SelectedIndex = -1;
				ColorItem colorItem = (ColorItem)e.AddedItems[0];
				SelectedColor = colorItem.Color;
				UpdateRecentColors(colorItem);
			}
		}

		private void RecentColor_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (e.AddedItems.Count > 0)
			{
				_availableColors.SelectedIndex = -1;
				_standardColors.SelectedIndex = -1;
				ColorItem colorItem = (ColorItem)e.AddedItems[0];
				SelectedColor = colorItem.Color;
			}
		}

		private void Popup_Opened(object sender, EventArgs e)
		{
			LoadRecentColors();
		}

		private void OkButtonOnClick(object sender, RoutedEventArgs e)
		{
			CloseColorPicker(true);
		}

		private void CloseColorPicker(bool isFocusOnColorPicker)
		{
			if (IsOpen)
			{
				IsOpen = false;
			}
			ReleaseMouseCapture();
			if (isFocusOnColorPicker && _toggleButton != null)
			{
				_toggleButton.Focus();
			}
			if (_recentColors.SelectedIndex == -1)
			{
				UpdateRecentColors(new ColorItem(SelectedColor, SelectedColorText));
			}
			_availableColors.SelectedIndex = -1;
			_standardColors.SelectedIndex = -1;
			_recentColors.SelectedIndex = -1;
			SaveRecentColors();
		}

		private void UpdateRecentColors(ColorItem selectedColorItem)
		{
			ColorItem colorItem = new ColorItem(selectedColorItem.Color, selectedColorItem.Name);
			ColorItem colorItem2 = RecentColors.FirstOrDefault((ColorItem c) => c.Equals(colorItem));
			if (colorItem2 == null)
			{
				RecentColors.Insert(0, colorItem);
			}
			else
			{
				RecentColors.Move(RecentColors.IndexOf(colorItem2), 0);
			}
			if (RecentColors.Count > 24)
			{
				RecentColors.RemoveAt(RecentColors.Count - 1);
			}
		}

		private string GetFormatedColorString(Color? colorToFormat)
		{
			if (!colorToFormat.HasValue)
			{
				return string.Empty;
			}
			return ColorUtilities.GetFormatedColorString(colorToFormat, UsingAlphaChannel);
		}

		private static ObservableCollection<ColorItem> CreateStandardColors()
		{
			return new ObservableCollection<ColorItem>
			{
				new ColorItem(Colors.Transparent, "Transparent"),
				new ColorItem(Colors.White, "White"),
				new ColorItem(Colors.Gray, "Gray"),
				new ColorItem(Colors.Black, "Black"),
				new ColorItem(Colors.Red, "Red"),
				new ColorItem(Colors.Green, "Green"),
				new ColorItem(Colors.Blue, "Blue"),
				new ColorItem(Colors.Yellow, "Yellow"),
				new ColorItem(Colors.Orange, "Orange"),
				new ColorItem(Colors.Purple, "Purple")
			};
		}

		private static ObservableCollection<ColorItem> CreateAvailableColors()
		{
			ObservableCollection<ColorItem> observableCollection = new ObservableCollection<ColorItem>();
			foreach (KeyValuePair<string, Color> knownColor in ColorUtilities.KnownColors)
			{
				if (!string.Equals(knownColor.Key, "Transparent"))
				{
					ColorItem item = new ColorItem(knownColor.Value, knownColor.Key);
					if (!observableCollection.Contains(item))
					{
						observableCollection.Add(item);
					}
				}
			}
			return observableCollection;
		}

		private void SaveRecentColors()
		{
			RegistryHelpers.SetValue("RecentColors", string.Join(";", RecentColors.Select((ColorItem c) => c.Color.Value.ToString())));
		}

		private void LoadRecentColors()
		{
			RecentColors.Clear();
			string[] array = RegistryHelpers.GetValue("RecentColors").Split(';');
			foreach (string value in array)
			{
				if (string.IsNullOrEmpty(value))
				{
					continue;
				}
				object obj = ColorConverter.ConvertFromString(value);
				if (obj is Color)
				{
					Color color = (Color)obj;
					if (true)
					{
						RecentColors.Add(new ColorItem(color, color.GetColorName()));
					}
				}
			}
		}

		private bool IsColorString(string s)
		{
			return Regex.IsMatch(s, "^#(?:[0-9a-fA-F]{3,4}){1,2}$");
		}

		private void CopyToClipboard(string str)
		{
			for (int i = 0; i < 10; i++)
			{
				try
				{
					Clipboard.SetText(str);
					break;
				}
				catch
				{
				}
				Thread.Sleep(10);
			}
		}

		private string GetFromClipboard()
		{
			for (int i = 0; i < 10; i++)
			{
				try
				{
					return Clipboard.GetText();
				}
				catch
				{
				}
				Thread.Sleep(10);
			}
			return string.Empty;
		}
	}
}
