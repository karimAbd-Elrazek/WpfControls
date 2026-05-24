# Architecture

## Three projects, one solution

```
WpfThemes.sln
 ├─ Localization           class library (net48)
 ├─ WpfThemes              WPF class library (net48, UseWPF + UseWindowsForms)
 └─ WpfThemes.Demo         WinExe (net48, WPF) — references WpfThemes
```

Dependency direction: `WpfThemes.Demo  →  WpfThemes  →  Localization`. Localization stays
isolated (no WPF, just XML + Registry), so it can be reused by non-WPF apps.

## Build configuration

| Setting             | WpfThemes               | Localization | WpfThemes.Demo          |
|---------------------|-------------------------|--------------|-------------------------|
| `Sdk`               | Microsoft.NET.Sdk.WindowsDesktop | Microsoft.NET.Sdk | Microsoft.NET.Sdk.WindowsDesktop |
| `TargetFramework`   | net48                   | net48        | net48                   |
| `OutputType`        | (Library)               | (Library)    | WinExe                  |
| `UseWPF`            | true                    | —            | true                    |
| `UseWindowsForms`   | true (for FormsTextBox) | —            | —                       |
| `LangVersion`       | latest                  | latest       | latest                  |
| `AllowUnsafeBlocks` | true (Win32 interop)    | —            | —                       |
| `GenerateAssemblyInfo` | false (we ship our own) | false   | (default)               |
| Extra packages      | Microsoft.Xaml.Behaviors.Wpf 1.1.135 | — | Microsoft.Xaml.Behaviors.Wpf 1.1.135 |

## WpfThemes assembly metadata

`WpfThemes/Properties/AssemblyInfo.cs` declares:

```csharp
[assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]
[assembly: XmlnsPrefix    ("https://wpfthemes/winfx/xaml/controls",    "wt")]
[assembly: XmlnsDefinition("https://wpfthemes/winfx/xaml/controls",    "WpfThemes")]
[assembly: XmlnsDefinition("https://wpfthemes/winfx/xaml/controls",    "WpfThemes.Controls")]
[assembly: XmlnsDefinition("https://wpfthemes/winfx/xaml/transitionz", "WpfThemes.Transitions")]
[assembly: XmlnsPrefix    ("https://wpfthemes/winfx/xaml/transitionz", "ts")]
```

So a consumer can write either `xmlns:wt="https://wpfthemes/winfx/xaml/controls"` or the
explicit `xmlns:controls="clr-namespace:WpfThemes.Controls;assembly=WpfThemes"` — both work.

`themes/Generic.xaml` is auto-loaded by WPF because of the `ThemeInfo` attribute, so
default control templates register without any explicit merge from the consumer.

## Namespace map

| Folder                                      | Namespace                                   |
|---------------------------------------------|---------------------------------------------|
| `ControlzEx/`                               | `ControlzEx` (BadgedEx, KeyboardNavigationEx, PopupEx, PropertyChangeNotifier, BadgePlacementMode) |
| `ControlzEx.Standard/`                      | `ControlzEx.Standard` (Win32 interop)       |
| `ControlzEx.Native/`                        | `ControlzEx.Native`                         |
| `ControlzEx.Windows.Shell/`                 | `ControlzEx.Windows.Shell` (WindowChrome)   |
| `WpfThemes/`                                | `WpfThemes` (ThemeManager, Theme, RelayCommand, RegistryHelpers, AppName) |
| `WpfThemes.Actions/`                        | `WpfThemes.Actions` (CommandTriggerAction, CloseFlyoutAction) |
| `WpfThemes.Behaviours/`                     | `WpfThemes.Behaviours`                      |
| `WpfThemes.ColorPicker.Behaviours/`         | `WpfThemes.ColorPicker.Behaviours`          |
| `WpfThemes.ColorPicker.Controls/`           | `WpfThemes.ColorPicker.Controls`            |
| `WpfThemes.ColorPicker.Converters/`         | `WpfThemes.ColorPicker.Converters`          |
| `WpfThemes.ColorPicker.Core.Input/`         | `WpfThemes.ColorPicker.Core.Input`          |
| `WpfThemes.ColorPicker.Core.Media/`         | `WpfThemes.ColorPicker.Core.Media`          |
| `WpfThemes.ColorPicker.Core.Utilities/`     | `WpfThemes.ColorPicker.Core.Utilities`      |
| `WpfThemes.ColorPicker.Models/`             | `WpfThemes.ColorPicker.Models`              |
| `WpfThemes.ColorPicker.Primitives/`         | `WpfThemes.ColorPicker.Primitives`          |
| `WpfThemes.ColorPicker.Themes/`             | `WpfThemes.ColorPicker.Themes`              |
| `WpfThemes.Controls/`                       | `WpfThemes.Controls` (most controls)        |
| `WpfThemes.Controls.Dialogs/`               | `WpfThemes.Controls.Dialogs`                |
| `WpfThemes.Controls.Helpers/`               | `WpfThemes.Controls.Helpers`                |
| `WpfThemes.Controls.Transitions/`           | `WpfThemes.Controls.Transitions`            |
| `WpfThemes.Controls.TreeList/`              | `WpfThemes.Controls.TreeList`               |
| `WpfThemes.Controls.ValueBoxes/`            | `WpfThemes.Controls.ValueBoxes`             |
| `WpfThemes.Converters/`                     | `WpfThemes.Converters`                      |
| `WpfThemes.Converters.CircularProgressBar/` | `WpfThemes.Converters.CircularProgressBar`  |
| `WpfThemes.Styles/`                         | `WpfThemes.Styles` (just `NumericValues`)   |
| `WpfThemes.Transitions/`                    | `WpfThemes.Transitions`                     |
| `WpfThemes.Transitions.AttachedBehaviors/`  | `WpfThemes.Transitions.AttachedBehaviors`   |
| `WpfThemes.Transitions.Extensions/`         | `WpfThemes.Transitions.Extensions`          |

The folder-name-as-namespace convention is an ILSpy artifact (one flat folder per
namespace) — semantically equivalent to a normal nested layout.

## XAML resource layout

```
WpfThemes/
├── styles/                      ← root-level style dictionaries, no x:Class
│   ├── colors.xaml              ← Color + brush palette (defaults; overridden by themes)
│   ├── icons.xaml               ← named Path/Geometry icon resources
│   ├── controls.xaml            ← MASTER dict that merges every controls.*.xaml below
│   ├── controls.badged.xaml
│   ├── controls.buttons.xaml
│   ├── controls.card.xaml
│   ├── controls.checkbox.xaml
│   ├── controls.combobox.xaml
│   ├── controls.contentcontrolex.xaml
│   ├── controls.datagrid.xaml + controls.datagrid.combobox.xaml
│   ├── controls.expander.xaml
│   ├── controls.flipper.xaml
│   ├── controls.flyout.xaml + flyoutscontrol.xaml
│   ├── controls.formstextbox.xaml
│   ├── controls.gridsplitter.xaml
│   ├── controls.groupbox.xaml
│   ├── controls.hyperlink.xaml
│   ├── controls.listbox.xaml
│   ├── controls.listview.xaml
│   ├── controls.menu.xaml
│   ├── controls.metrocontentcontrol.xaml
│   ├── controls.numericbox.xaml
│   ├── controls.passwordbox.xaml
│   ├── controls.popupbox.xaml
│   ├── controls.progressbar.xaml
│   ├── controls.radiobutton.xaml
│   ├── controls.richtextbox.xaml
│   ├── controls.scrollbar.xaml
│   ├── controls.shadows.xaml
│   ├── controls.slider.xaml
│   ├── controls.smarthint.xaml
│   ├── controls.tabcontrol.xaml
│   ├── controls.textblock.xaml
│   ├── controls.textbox.xaml
│   ├── controls.togglebutton.xaml
│   ├── controls.tooltip.xaml
│   ├── controls.transitioningcontentcontrol.xaml
│   ├── controls.treelist.xaml
│   ├── controls.treeview.xaml
│   ├── controls.validationerrortemplate.xaml
│   ├── NumericValues.xaml      ← partial class WpfThemes.Styles.NumericValues
│   ├── themedwindow.xaml       ← ThemedWindow default template
│   ├── thumb.xaml
│   ├── windowbuttoncommands.xaml + windowcommands.xaml
│   ├── newyeardecorationimage.xaml  (x:Shared="False" Canvas — joke decoration)
│   └── themes/                 ← 34 theme dictionaries, see Themes doc
├── themes/
│   ├── Generic.xaml            ← auto-loaded; registers default templates
│   └── dialogs/basedialog.xaml ← BaseDialog default template
├── colorpicker/                ← ColorPicker-specific styles
│   ├── controls/, primitives/, themes/
├── transitions/                ← transition styles
│   ├── themes/
└── WpfThemes/Controls/Dialogs/ ← XAMLs that have x:Class (code-behind partials)
    ├── InputDialog.xaml
    ├── MessageDialog.xaml
    └── ProgressDialog.xaml
```

### Why two `styles/` and `themes/` locations?

- Files with `x:Class` need to live in folders that match the namespace path so the BAML
  generator produces consistent paths. That's why dialog XAMLs are under
  `WpfThemes/Controls/Dialogs/`.
- Files referenced by pack URI (e.g. `pack://application:,,,/WpfThemes;component/Styles/...`)
  resolve case-insensitively to the embedded resource path. Most ResourceDictionaries don't
  have `x:Class`, so they live in flat lowercase folders for clarity.

## Resource flow

1. **`themes/Generic.xaml`** — auto-loaded by WPF because of `[assembly: ThemeInfo]`. It
   merges every `styles/controls.*.xaml` (Badged, Card, ThemedWindow, Flipper, …) plus the
   dialog dictionaries. So **the default control templates are always available** without
   the consumer doing anything.
2. **`styles/controls.xaml`** — merges the same set of control style files PLUS
   `colors.xaml` (the default color palette). Consumers merge this into `App.Resources` if
   they want the *named* styles (like `AccentButton`) and the brush palette.
3. **`styles/themes/<Name>.xaml`** — one of 34 theme dictionaries. Each carries
   `Theme.Name`, `Theme.DisplayName`, `Theme.IsDark`, every `*Color`, every `*Brush`. Merge
   one into `App.Resources` **after** `styles/controls.xaml` so it wins on key collisions.
4. Consumer XAML uses `{DynamicResource AccentColorBrush}` etc. — `DynamicResource` so
   theme swaps take effect at runtime.
