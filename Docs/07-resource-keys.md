# Resource keys reference

This is a guide to the named resource keys (~600 across the library). Listing every key
is not useful; this doc groups them by purpose and lists the headline keys per group so
you know what's available. To exhaustively enumerate a category, grep `styles/`:

```bash
grep -h 'x:Key="' styles/colors.xaml         # 99 palette keys
grep -h 'x:Key="' styles/controls.buttons.xaml
…
```

## Colors and brushes (in `styles/colors.xaml`; overridden by every theme)

### Palette colors (per theme)

| Color key                    | Brush key                       |
|------------------------------|---------------------------------|
| `AccentColor`                | `AccentColorBrush`              |
| `WhiteColor`                 | `WhiteBrush`                    |
| `BlackColor`                 | `BlackBrush`                    |
| `WindowBackgroundColor`      | `WindowBackgroundColorBrush`    |
| `WindowTitleColor`           | `WindowTitleColorBrush`         |
| `ErrorColor`                 | `ErrorBrush`                    |
| `ForegroundForAccentedColor` | `ForegroundForAccentedBrush`    |
| `GrayColor` (various)        | `GrayBrush`, `DarkGrayBrush`, `FlatButtonGrayBrush` |

### Button palette

| `Button*BackgroundColor` / `Brush` | `Button*BorderColor` / `Brush` | `Button*ForegroundColor` / `Brush` |
|------------------------------------|--------------------------------|------------------------------------|
| `ButtonAccentBackgroundBrush`      | `ButtonAccentBorderBrush`      | `ButtonAccentForegroundBrush`      |
| `ButtonHoverBackgroundBrush`       | `ButtonHoverBorderBrush`       | `ButtonHoverForegroundBrush`       |
| `ButtonPressedBackgroundBrush`     | `ButtonPressedBorderBrush`     | `ButtonPressedForegroundBrush`     |
| `ButtonDisabledBackgroundBrush`    | `ButtonDisabledBorderBrush`    | `ButtonDisabledForegroundBrush`    |
| `ButtonForGrayBackgroundBrush`     |                                |                                    |

### Hyperlink / TextBlock

`Brushes.Hyperlink`, `Brushes.HyperlinkMouseOver`, `TextBlock.HeaderBrush`, etc.

### Flyout / Card / Dialog

`FlyoutBackgroundBrush`, `FlyoutForegroundBrush`, `FlyoutLightBrush`, `FlyoutDarkBrush`,
`FlyoutAccentBrush`, `CardBackground`, `DialogBackground`, `DialogForeground`.

### State

`HighlightBrush`, `MouseOverBrush`, `SelectionBrush`, `ControlsValidationBrush`,
`DisableOpacity` (double, ~0.5).

## Sizes / corners / paddings

| Key                          | Type     | Default            |
|------------------------------|----------|--------------------|
| `DefaultMargin`              | Thickness | `4`               |
| `BoxesCornerRadius`          | CornerRadius |                |
| `ButtonsCornerRadius` / `ButtonCornerRadius` | CornerRadius |    |
| `CardCornerRadius`           | CornerRadius |                |
| `DialogCornerRadius`         | CornerRadius |                |
| `ExpanderCornerRadius`       | CornerRadius |                |
| `FlipperCornerRadius`        | CornerRadius |                |
| `Sizes.InputMinHeight`       | Double   |                    |
| `Sizes.InlineInputMinHeight` | Double   |                    |

## Fonts (in `styles/NumericValues.xaml`)

| Key                  | Type                     |
|----------------------|--------------------------|
| `DefaultFont`        | FontFamily — primary text |
| `HeaderFontFamily`   | FontFamily — headings     |
| `ContentFontFamily`  | FontFamily — body         |
| `MonoFontFamily`     | FontFamily — monospace    |

## Shadows

`Depth.Card`, `Depth0`..`Depth5` (DropShadowEffect resources).

## Icon geometries (`styles/icons.xaml`)

Named geometry/Canvas resources for icons. Keys like `Icons.Plus`, `Icons.Cross`,
`Icons.ChevronDown`, etc. Render via `controls:Icon Kind="Plus"` or directly with
`{StaticResource Icons.Plus}` into a `Path.Data` / `ContentControl.Content`.

## Named control styles

### Buttons (`styles/controls.buttons.xaml`)

| Key                          | Notes                                   |
|------------------------------|-----------------------------------------|
| `AccentButton`               | Accent-color background                 |
| `TransparentAccentButton`    | Accent foreground, transparent bg       |
| `FlatButton`                 | Flat, text only                         |
| `FlatButtonForIcon`          | Tight flat for icon buttons             |
| `ToolButton`                 | Tool/strip style                        |
| `AccentRoundButton`          | Round pill                              |
| `AccentRoundLargeButton`     | Larger round pill                       |
| `TransparentRoundButton`     | Round transparent                       |
| `BaseMetroWindowButtonStyle` | Window-button base                      |
| `CloseWindowButtonStyle`     | The X button                            |

### Text inputs (`styles/controls.textbox.xaml`, `.passwordbox.xaml`, `.richtextbox.xaml`)

`BorderlessTextBox` (key for a flat TextBox style), `FloatingHintTextBoxTemplate`,
`SmartHintTextBoxStyle`, etc.

### ComboBox (`styles/controls.combobox.xaml`)

`ComboBox` (default), `ComboBoxEditableTextBox`, `ComboBoxItemStyle`,
`ComboBoxItemSelectedCollapsedStyle`, `ComboBoxToggleButton`, `FloatingHintComboBoxTemplate`,
`PopupContentClassicTemplate` / `PopupContentDownTemplate` / `PopupContentUpTemplate`.

### Lists (`styles/controls.listbox.xaml`, `.listview.xaml`, `.treeview.xaml`, `.treelist.xaml`)

Default styles applied automatically; named keys when you need a variant
(`ScrollableListBox`, `CompactListBoxItem`, etc. — see file).

### Menus / popups (`styles/controls.menu.xaml`, `controls.popupbox.xaml`)

`MenuItem`, `Menu`, `Separator`, `PopupBoxToggleButton`.

### Misc

`Card` (in `controls.card.xaml`), `CardFlipper` (in `controls.flipper.xaml`),
`Badged` (in `controls.badged.xaml`), `ContentControlEx`,
`MetroContentControl`, `Flyout`, `FlyoutsControl`, `NumericBox`, `PopupBox`, `ProgressBar`,
`Slider`, `Thumb`, `TabControl`, `Expander`, `GroupBox`, `TreeView`, `TreeList`, `ToolTip`,
`Hyperlink`, `RichTextBox`, `ScrollBar`, `GridSplitter`.

### Converters (statically registered as resources in some XAMLs)

- `BooleanToVisibilityConverter`
- `InverseBoolToVisConverter`
- `BrushRoundConverter`
- `BottomCornerRadiusToZeroConverter`
- `MathAddConverter`
- `FactorToDoubleConverter`

There are 30+ `IValueConverter` implementations in `WpfThemes.Converters` —
instantiate with `<converters:XConverter />` and `x:Key`, or use one of the resources
above when available.

## Discovering keys for a specific control

```bash
# Examples
grep 'x:Key=' styles/controls.buttons.xaml      | grep -oE 'x:Key="[^"]+"'
grep 'x:Key=' styles/controls.numericbox.xaml   | grep -oE 'x:Key="[^"]+"'
```

…or in Rider, ctrl-shift-F (Find in Files) for `x:Key="…"` in `styles/`.
