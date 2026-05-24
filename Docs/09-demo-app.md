# Demo app — `WpfThemes.Demo`

A WinExe (`net48`, WPF) bundled in the solution that demonstrates every public control
and helper. Acts as both a visual reference and a regression test surface.

## Run

- Rider: set `WpfThemes.Demo` as startup, F5.
- CLI: `dotnet run --project "04-Own Lib\WpfThemes.Demo\WpfThemes.Demo.csproj"`.

## Layout

```
WpfThemes.Demo/
├── WpfThemes.Demo.csproj
├── App.xaml            ← merges WpfThemes/styles/controls.xaml + initial theme
├── App.xaml.cs
├── MainWindow.xaml     ← ThemedWindow with nav + theme switcher
├── MainWindow.xaml.cs
├── DemoRegistry.cs     ← discovery via DemoAttribute
├── Pages/              ← demo UserControls (one per feature)
│   ├── ButtonsDemo.xaml + .cs
│   ├── TextInputsDemo.xaml + .cs
│   ├── TogglesDemo.xaml + .cs
│   ├── SelectionDemo.xaml + .cs
│   ├── ProgressDemo.xaml + .cs
│   ├── ContainersDemo.xaml + .cs
│   ├── MenusDemo.xaml + .cs
│   ├── DataGridDemo.xaml + .cs
│   ├── BadgedDemo.xaml + .cs
│   ├── FlipperDemo.xaml + .cs
│   ├── PopupBoxDemo.xaml + .cs
│   ├── DialogsDemo.xaml + .cs
│   ├── ColorPickerDemo.xaml + .cs
│   └── FlyoutDemo.xaml + .cs              (opens a sub-window)
└── Windows/
    └── FlyoutDemoWindow.xaml + .cs        (ThemedWindow with 4-sided Flyouts)
```

## Adding a new demo

Zero plumbing — only two steps:

1. Create a UserControl under `Pages/`:

   ```xml
   <!-- Pages/MyNewThingDemo.xaml -->
   <UserControl x:Class="WpfThemes.Demo.Pages.MyNewThingDemo"
                xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
       <StackPanel>
           <TextBlock Text="My new thing" FontSize="24" />
           …
       </StackPanel>
   </UserControl>
   ```

   ```csharp
   // Pages/MyNewThingDemo.xaml.cs
   using System.Windows.Controls;

   namespace WpfThemes.Demo.Pages
   {
       [Demo("Showcase", "My new thing", order: 99)]
       public partial class MyNewThingDemo : UserControl
       {
           public MyNewThingDemo() => InitializeComponent();
       }
   }
   ```

2. Rebuild. `DemoRegistry` discovers it via reflection on startup and it appears in the
   left nav under the chosen category.

### Demo categories used by the bundled demos

| Category    | Demo                            |
|-------------|---------------------------------|
| Inputs      | Buttons, Text inputs, Toggles, Selection |
| Indicators  | Progress & sliders              |
| Layout      | Tabs / Expander / GroupBox / Card, Menus / Tooltip / Text |
| Data        | DataGrid & TreeView             |
| Showcase    | Badged, Flipper, PopupBox, Dialogs, ColorPicker, Flyout |

Categories are arbitrary strings; create new ones as you like.

## `DemoRegistry` internals

```csharp
[AttributeUsage(AttributeTargets.Class)]
public sealed class DemoAttribute : Attribute
{
    public string Category { get; }
    public string Title { get; }
    public int Order { get; }
    public DemoAttribute(string category, string title, int order = 0);
}

public sealed class DemoItem
{
    public string Category { get; set; }
    public string Title { get; set; }
    public int Order { get; set; }
    public Type PageType { get; set; }
}

public static class DemoRegistry
{
    public static IReadOnlyList<DemoItem> All { get; }
    public static IEnumerable<IGrouping<string, DemoItem>> Grouped();
}
```

`Discover()` walks `Assembly.GetExecutingAssembly().GetTypes()`, picks every `UserControl`
with a `[Demo]` attribute, and builds a list. The `Grouped()` projection orders by
`Category` then `Order` then `Title`.

## MainWindow internals

- Hosts the nav (an ItemsControl bound to `DemoRegistry.Grouped()`) and a
  `ContentControl x:Name="DemoHost"` that swaps content when a nav radio button is
  checked.
- Theme switcher: a ComboBox in `ThemedWindow.RightWindowCommands` shows
  `ThemeManager.Themes` (DisplayMemberPath = `DisplayName`). `SelectionChanged` does a
  manual merged-dict swap (see [Themes](03-themes.md)) so the change is visible
  immediately and robust to merge-order quirks.

## Why a single demo project?

It lets the gallery exercise the library exactly as a downstream consumer would (with
ProjectReference, App.xaml merge, ThemedWindow inheritance, etc.). Adding new lib
features → add a new demo page → ship a regression artifact in one PR.
