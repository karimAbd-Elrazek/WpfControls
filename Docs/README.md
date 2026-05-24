# WpfThemes — Documentation

`WpfThemes` is a WPF theming + control library for `net48`, recreated from a decompiled
build of `ModPlusStyle.dll` and rebranded to be generic. Alongside it ships
`Localization` (XML/Registry-driven UI strings) and `WpfThemes.Demo` (a runnable gallery).

## Read in order

1. [Architecture](01-architecture.md) — solution layout, projects, references, build.
2. [Getting started](02-getting-started.md) — drop WpfThemes into your own WPF app.
3. [Themes](03-themes.md) — 34 built-in themes, runtime switching, custom themes.
4. [Controls](04-controls.md) — every public control with usage examples.
5. [Attached helpers](05-attached-helpers.md) — `*.Assist` static classes (HintAssist, ButtonAssist, …).
6. [Dialogs](06-dialogs.md) — `DialogManager` + Message / Input / Progress dialogs.
7. [Resource keys](07-resource-keys.md) — catalog of named styles, brushes, sizes, templates.
8. [Localization](08-localization.md) — `Localization.dll`, XML format, runtime API.
9. [Demo app](09-demo-app.md) — `WpfThemes.Demo`, demo registry, adding new demos.
10. [Decompilation notes](10-decompilation-notes.md) — quirks inherited from ILSpy round-trip.

## Quick facts

| Item                       | Value                                                   |
|----------------------------|---------------------------------------------------------|
| Solution                   | `04-Own Lib/WpfThemes.sln`                              |
| TFM                        | `net48` (Windows Desktop SDK, `UseWPF` + `UseWindowsForms`) |
| Root namespace             | `WpfThemes`                                             |
| xmlns URI                  | `https://wpfthemes/winfx/xaml/controls`                 |
| External NuGet             | `Microsoft.Xaml.Behaviors.Wpf 1.1.135`                  |
| Sibling project ref        | `Localization` (XML root `<Localization>`)              |
| Demo project               | `WpfThemes.Demo` (WinExe, runs the gallery)             |
| Number of themes           | 34                                                      |
| Public controls            | ~30 (see [Controls](04-controls.md))                    |
| Attached helper classes    | 20 (see [Attached helpers](05-attached-helpers.md))     |

## Solution layout

```
04-Own Lib/
├── WpfThemes.sln                       ← one solution, 3 projects
├── Docs/                               ← this folder
├── Localization/
│   ├── Localization.csproj
│   ├── Localization/LanguageStorage.cs
│   ├── Languages/{de-DE,en-US,es-ES,ru-RU,uk-UA}.xml
│   └── Properties/AssemblyInfo.cs
├── WpfThemes/
│   ├── WpfThemes.csproj
│   ├── Properties/AssemblyInfo.cs
│   ├── app.ico                         ← embedded as <Resource>
│   ├── ControlzEx/                     namespace ControlzEx
│   ├── ControlzEx.Standard/            namespace ControlzEx.Standard (Win32 interop)
│   ├── ControlzEx.Native/              namespace ControlzEx.Native
│   ├── ControlzEx.Windows.Shell/       namespace ControlzEx.Windows.Shell
│   ├── WpfThemes/                      root namespace (ThemeManager, RegistryHelpers, …)
│   ├── WpfThemes.Actions/              Behaviors actions (CommandTriggerAction, CloseFlyoutAction)
│   ├── WpfThemes.Behaviours/           Behaviors (PasswordBoxBindingBehavior, IgnoreMouseWheel, …)
│   ├── WpfThemes.Controls/             all interactive controls
│   ├── WpfThemes.Controls.Dialogs/     BaseDialog, DialogManager, MessageDialog, …
│   ├── WpfThemes.Controls.Helpers/     small helpers
│   ├── WpfThemes.Controls.Transitions/ TransitioningContentControl, AnimatedContentControl
│   ├── WpfThemes.Controls.TreeList/    TreeList + TreeNode
│   ├── WpfThemes.Controls.ValueBoxes/  BooleanBoxes
│   ├── WpfThemes.ColorPicker.*/        ColorPicker, ColorCanvas, primitives, converters
│   ├── WpfThemes.Converters/           value converters
│   ├── WpfThemes.Styles/               NumericValues (partial class for the named RD)
│   ├── WpfThemes.Transitions*/         Transitions infrastructure
│   ├── colorpicker/   *.xaml           ColorPicker theme XAMLs
│   ├── styles/        *.xaml           main control style dictionaries (Page items)
│   ├── styles/themes/ *.xaml           34 theme dictionaries
│   ├── themes/        Generic.xaml     auto-loaded default template registration
│   ├── themes/dialogs basedialog.xaml  base dialog template
│   └── transitions/   *.xaml           transition style dictionaries
└── WpfThemes.Demo/
    ├── WpfThemes.Demo.csproj           WinExe, refs WpfThemes
    ├── App.xaml / App.xaml.cs          merges controls.xaml + initial theme
    ├── MainWindow.xaml / .cs           ThemedWindow + nav + theme switcher
    ├── DemoRegistry.cs                 attribute-driven auto discovery
    ├── Pages/*.xaml + .cs              individual demo UserControls
    └── Windows/FlyoutDemoWindow.{xaml,cs}
```

## Build / run

```
dotnet build "04-Own Lib\WpfThemes.sln"
dotnet run --project "04-Own Lib\WpfThemes.Demo\WpfThemes.Demo.csproj"
```

In Rider, open `WpfThemes.sln`, set `WpfThemes.Demo` as startup project, F5.
