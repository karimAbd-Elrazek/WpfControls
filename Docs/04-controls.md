# Controls

All controls live in `WpfThemes.Controls` (or sub-namespaces). xmlns examples below assume:
```xml
xmlns:controls="clr-namespace:WpfThemes.Controls;assembly=WpfThemes"
```

---

## ThemedWindow

`WpfThemes.Controls.ThemedWindow : System.Windows.Window` — main themed window with
custom chrome, integrated title bar, flyouts, dialogs.

```xml
<controls:ThemedWindow Title="My App" Width="1000" Height="700">
    <controls:ThemedWindow.LeftWindowCommands>
        <controls:WindowCommands><TextBlock Text="Left commands" /></controls:WindowCommands>
    </controls:ThemedWindow.LeftWindowCommands>
    <controls:ThemedWindow.RightWindowCommands>
        <controls:WindowCommands><Button Content="Settings" /></controls:WindowCommands>
    </controls:ThemedWindow.RightWindowCommands>
    <controls:ThemedWindow.Flyouts>
        <controls:FlyoutsControl>
            <controls:Flyout Header="Left" Position="Left" Width="240" />
        </controls:FlyoutsControl>
    </controls:ThemedWindow.Flyouts>
    <Grid> … </Grid>
</controls:ThemedWindow>
```

Key DPs:

| Property                          | Type                            | Notes                                       |
|-----------------------------------|---------------------------------|---------------------------------------------|
| `LeftWindowCommands` / `RightWindowCommands` | `WindowCommands`     | Buttons/content in the title bar            |
| `WindowButtonCommands`            | `WindowButtonCommands`          | Min/Max/Close cluster (defaults provided)   |
| `Flyouts`                         | `FlyoutsControl`                | Container of `Flyout` items                 |
| `IconTemplate`                    | `DataTemplate`                  | Customize the title-bar icon                |
| `ShowIconOnTitleBar`              | `bool`                          |                                             |
| `ShowMinButton` / `ShowMaxRestoreButton` / `ShowCloseButton` | `bool` | Toggle window buttons              |
| `TitleBarHeight`                  | `int`                           | px                                          |
| `TitleBarBackground` / `Foreground` | `Brush`                       | Override title bar colors                   |
| `GlowBrush`                       | `Brush`                         | Outer-glow color                            |
| `SaveWindowPosition`              | `bool`                          | Persist size/pos across runs (registry)     |
| `IsAnyDialogOpen`                 | `bool` (read-only)              | True while a `BaseDialog` is shown          |

Routed events: `WindowTransitionCompleted`, `FlyoutsStatusChanged`,
`ClosingWindowEventHandler` (overridable cancel hook).

---

## Buttons (no class; just named styles)

`<Button>` picks up the default themed style automatically. Named variants:

| Style key                | Looks like                                                |
|--------------------------|-----------------------------------------------------------|
| `AccentButton`           | Accent-colored solid button                               |
| `AccentRoundButton`      | Pill, accent                                              |
| `AccentRoundLargeButton` | Larger pill                                               |
| `TransparentAccentButton`| Transparent + accent foreground                           |
| `FlatButton`             | Flat, text only, hover-tinted                             |
| `FlatButtonForIcon`      | Tight flat — for icon-only buttons                        |
| `ToolButton`             | Tool/strip style                                          |
| `TransparentRoundButton` | Round + transparent                                       |
| `BorderlessTextBox`*     | (TextBox)                                                 |
| `BaseMetroWindowButtonStyle` | Min/Max/Close kind                                    |
| `CloseWindowButtonStyle` | Specifically the X                                        |

`<RepeatButton>` and `<ToggleButton>` also have themed default styles.

---

## TextBox / PasswordBox / RichTextBox

Default themed style applies automatically. Use `HintAssist.Hint` to add a floating
placeholder:

```xml
<TextBox controls:HintAssist.Hint="Email" Width="260" />
<PasswordBox controls:HintAssist.Hint="Password" Width="260" />
<RichTextBox Height="120" />
```

Also: `controls:TextFieldAssist.HasClearButton="True"`, `BorderlessTextBox` style key,
`SmartHint` support (animated floating hint).

---

## NumericBox

`WpfThemes.Controls.NumericBox : Control` — numeric input with +/- spinners and validation.

```xml
<controls:NumericBox Value="42" Minimum="0" Maximum="100" />
<controls:NumericBox Value="3.14" Minimum="-10" Maximum="10"
                     Interval="0.1" StringFormat="0.00" />
```

Key DPs: `Value` (double?), `Minimum`, `Maximum`, `Interval`, `Delay`, `StringFormat`,
`HideUpDownButtons`, `InterceptManualEnter`, `Speedup`, `NumericInputMode`,
`DecimalPointCorrection`, `Culture`, `ParsingNumberStyle`.

Routed events: `ValueChanged`, `ValueIncremented`, `ValueDecremented`, `DelayChanged`,
`MaximumReached`, `MinimumReached`.

---

## CheckBox / RadioButton / ToggleButton

Default themed styles. `RadioButton` supports `GroupName`. `ToggleButton` supports the
themed style automatically.

---

## ComboBox

Default themed style. Editable + filtering supported. Use `ComboBoxAssist.*` attached
props for hints/cornering. Named keys:

- `ComboBox` (default style key)
- `ComboBoxEditableTextBox`
- `ComboBoxItemStyle`, `ComboBoxItemSelectedCollapsedStyle`, `ComboBoxToggleButton`
- `FloatingHintComboBoxTemplate`

---

## ListBox / ListView / DataGrid / TreeView

All have themed default styles. ListView's GridView is themed. DataGrid has its own
combobox column style (`controls.datagrid.combobox.xaml`).

`controls:ListBoxAssist.IsToggle="True"` — items act as toggles.
`controls:ListViewAssist.EnableColumnVirtualization` etc.
`controls:DataGridAssist.CellPadding` / `.AutoGeneratedCheckBoxStyle`.

---

## TreeList

`WpfThemes.Controls.TreeList` — tree + grid hybrid (rows are tree nodes, columns are grid
columns). Use:

```xml
<controls:TreeList>
    <controls:TreeList.Columns>
        <GridViewColumn Header="Name" />
        <GridViewColumn Header="Size" />
    </controls:TreeList.Columns>
</controls:TreeList>
```

Bind to an `ITreeModel` source. See `WpfThemes.Controls.TreeList/ITreeModel.cs`.

---

## TabControl / Expander / GroupBox

All themed. Attached helpers:
- `TabControlAssist.UnderlinedSelectedTab`
- `ExpanderAssist.HeaderForeground`
- `GroupBoxAssist.HeaderPadding`

---

## Badged

`controls:Badged : ControlzEx.BadgedEx : ContentControl` — wraps a control with a badge
overlay.

```xml
<controls:Badged Badge="3" czex:BadgedEx.BadgePlacementMode="TopRight">
    <Button Content="Inbox" />
</controls:Badged>
```

(`xmlns:czex="clr-namespace:ControlzEx;assembly=WpfThemes"`)

Placement modes: `TopLeft`, `Top`, `TopRight`, `Right`, `BottomRight`, `Bottom`,
`BottomLeft`, `Left`. Inherited DPs from BadgedEx: `Badge` (object), `BadgeBackground`,
`BadgeForeground`, `BadgePlacementMode`, `IsBadgeSet` (read-only).

Routed event: `BadgeChanged`.

---

## Card

`controls:Card : ContentControl` — elevated surface w/ shadow.

```xml
<controls:Card Padding="16" controls:ShadowAssist.ShadowDepth="Depth2">
    <StackPanel>
        <TextBlock Text="Title" FontSize="16" FontWeight="SemiBold" />
        <TextBlock Text="Body" Opacity="0.7" />
    </StackPanel>
</controls:Card>
```

Use `controls:ShadowAssist.ShadowDepth` to pick `Depth0..5`.

---

## Flipper

`controls:Flipper : Control` — two-sided card; toggles between Front and Back via the
`Flipper.FlipCommand` static `RoutedCommand`.

```xml
<controls:Flipper x:Name="MyFlipper" Width="320" Height="200">
    <controls:Flipper.FrontContent> <Border Background="Red"  /> </controls:Flipper.FrontContent>
    <controls:Flipper.BackContent>  <Border Background="Blue" /> </controls:Flipper.BackContent>
</controls:Flipper>
<Button Content="Flip" Click="(s,e) => Flipper.FlipCommand.Execute(null, MyFlipper)" />
```

Also a named `CardFlipper` style (uses card shadow).

Routed event: `IsFlippedChanged`.

---

## Flyout

`controls:Flyout : HeaderedContentControl` — slide-in panel attached to a `ThemedWindow`.

```xml
<controls:ThemedWindow.Flyouts>
    <controls:FlyoutsControl>
        <controls:Flyout Header="Settings" Position="Right" Width="320"
                         IsModal="False" Theme="Adapt" />
    </controls:FlyoutsControl>
</controls:ThemedWindow.Flyouts>
```

Key DPs: `Position` (Left/Right/Top/Bottom), `IsOpen`, `IsModal`, `IsPinned`,
`AreAnimationsEnabled`, `AnimateOnPositionChange`, `AnimateOpacity`,
`CloseButtonVisibility`, `ExternalCloseButton`, `FocusedElement`,
`IsAutoCloseEnabled` / `AutoCloseInterval` (auto-dismiss), `Theme`
(`Light` / `Dark` / `Accent` / `Adapt` / `Inverse`).

Routed events: `IsOpenChanged`, `ClosingFinished`.

Action: `WpfThemes.Actions.CloseFlyoutAction` — useable as a Microsoft.Xaml.Behaviors
trigger action to close the host flyout.

---

## PopupBox

`controls:PopupBox : ContentControl` — toggle + dropdown panel.

```xml
<controls:PopupBox StaysOpen="False">
    <controls:PopupBox.ToggleContent>
        <Button Content="≡ Menu" Padding="14,6" />
    </controls:PopupBox.ToggleContent>
    <controls:PopupBox.PopupContent>
        <StackPanel MinWidth="180">
            <Button Content="Item 1" Style="{StaticResource FlatButton}" />
            <Button Content="Item 2" Style="{StaticResource FlatButton}" />
        </StackPanel>
    </controls:PopupBox.PopupContent>
</controls:PopupBox>
```

DPs: `ToggleContent`, `ToggleCheckedContent`, `PopupContent`, `IsPopupOpen`, `StaysOpen`,
`PlacementMode` (PopupBoxPlacementMode enum), `PopupMode` (Click / MouseOver / MouseOverEager),
`UnfurlOrientation` (Horizontal / Vertical).

Routed events: `ToggleCheckedContentClick`, `Opened`, `Closed`.

---

## Ripple

`controls:Ripple : ContentControl` — material-style click ripple. Used inside templates.
Attached `RippleAssist.Feedback="…"`, `RippleAssist.IsCentered`, `RippleAssist.IsDisabled`.

---

## ContentControlEx

`controls:ContentControlEx : ContentControl` — adds `ContentCharacterCasing` (Normal,
Upper, Lower), inherited header behavior. Used as base for several other controls.

---

## MetroContentControl

`controls:MetroContentControl : ContentControl` — slides content in/out on
`OnContentChanged`. Useful for navigation panels.

DPs: `OnlyLoadTransition`, `ReverseTransition`, `TransitionsEnabled`.
Routed event: `TransitionCompleted`.

---

## TransitioningContentControl

`WpfThemes.Controls.Transitions.TransitioningContentControl` — animates content swaps with
a configurable `Transition` (Default, Up, Down, Left, Right, LeftReplace, Drop, …).
Companion: `AnimatedContentControl`.

---

## MetroThumb / MetroThumbContentControl

Specialized `Thumb` derivatives used by the window-titlebar drag and Flyout drag. Rarely
needed directly.

---

## Tile

`controls:Tile : Button` — large flat tile (Metro-style). Named: `Tile`, supports
`TileWidth`, `TileHeight`, `Count` (numeric badge).

---

## Icon

`controls:Icon : Control` — display a named geometry from `styles/icons.xaml`:
```xml
<controls:Icon Kind="Plus" Width="20" Height="20" />
```
(Icon names match keys in `styles/icons.xaml`.)

---

## Smart hint

`SmartHint` is the floating-hint behavior used by themed `TextBox` / `ComboBox` /
`PasswordBox`. Driven by `HintAssist.Hint`, `HintAssist.IsFloating`,
`HintAssist.FloatingScale`, `HintAssist.FloatingOffset`, `HintAssist.HintOpacity`.

---

## FormsTextBox / TextBoxOverlayWF

`controls:FormsTextBox` is a `System.Windows.Controls.TextBox` subclass that hosts a
WindowsForms `TextBox` underneath for native input features (IME edge cases, the legacy
overlay). Needs `<UseWindowsForms>true</UseWindowsForms>` in the consuming project
(already set in WpfThemes). Use only if you specifically need WinForms input behaviors;
the regular themed `<TextBox>` is the right choice 99% of the time.

---

## ColorPicker

`WpfThemes.ColorPicker.Controls.ColorPicker` and `ColorCanvas`:

```xml
<cp:ColorPicker Width="280" />
<cp:ColorCanvas Width="320" Height="280" />
```
(`xmlns:cp="clr-namespace:WpfThemes.ColorPicker.Controls;assembly=WpfThemes"`)

DPs: `SelectedColor`, `AvailableColors` / `RecentColors`, `ShowAvailableColors`,
`ShowRecentColors`, `ShowStandardColors`, `UsingAlphaChannel`, `ColorMode`
(ColorCanvas / ColorPalette).

Routed event: `SelectedColorChanged`.

---

## Dialogs (BaseDialog + built-ins)

See [Dialogs](06-dialogs.md). The base class is `WpfThemes.Controls.Dialogs.BaseDialog`;
built-in implementations:
- `MessageDialog`
- `InputDialog`
- `ProgressDialog`
- `CustomDialog` (host your own content)

---

## ClipBorder

`controls:ClipBorder : Decorator` — applies rounded-corner clipping to its child. Use when
you need clipping with `CornerRadius` rather than just visual rounding.

---

## Transitions / Animations

See `WpfThemes.Transitions` namespace + `transitions/` resource folder for the full
in/out animation toolkit (`TranslateParams`, `OpacityParams`, `BlurParams`, etc., used as
markup extensions on `transitions:Transitions.Translate` etc.).
