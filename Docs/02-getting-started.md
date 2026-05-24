# Getting started — drop WpfThemes into your own WPF app

## 1. Reference the libs

```xml
<!-- YourApp.csproj -->
<Project Sdk="Microsoft.NET.Sdk.WindowsDesktop">
  <PropertyGroup>
    <TargetFramework>net48</TargetFramework>
    <OutputType>WinExe</OutputType>
    <UseWPF>true</UseWPF>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="..\WpfThemes\WpfThemes.csproj" />
    <!-- Localization is referenced transitively, but if you call its API directly: -->
    <ProjectReference Include="..\Localization\Localization.csproj" />
  </ItemGroup>
  <ItemGroup>
    <!-- Localization expects language XMLs at <bin>\Languages\, side-by-side with the EXE. -->
    <Content Include="..\Localization\Languages\*.xml">
      <Link>Languages\%(Filename)%(Extension)</Link>
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </Content>
  </ItemGroup>
</Project>
```

## 2. App.xaml

```xml
<Application x:Class="YourApp.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             StartupUri="MainWindow.xaml">
  <Application.Resources>
    <ResourceDictionary>
      <ResourceDictionary.MergedDictionaries>
        <ResourceDictionary Source="pack://application:,,,/WpfThemes;component/styles/controls.xaml" />
        <ResourceDictionary Source="pack://application:,,,/WpfThemes;component/styles/themes/LightBlue.xaml" />
      </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
  </Application.Resources>
</Application>
```

The theme dict MUST be merged AFTER `controls.xaml` so the theme's brushes win.

## 3. MainWindow — use `ThemedWindow`

```xml
<controls:ThemedWindow
    x:Class="YourApp.MainWindow"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:controls="clr-namespace:WpfThemes.Controls;assembly=WpfThemes"
    Title="My App" Width="900" Height="600">
    <Grid>
        <Button Content="Click me" Style="{StaticResource AccentButton}"
                Width="160" Height="40" />
    </Grid>
</controls:ThemedWindow>
```

```csharp
using WpfThemes.Controls;
public partial class MainWindow : ThemedWindow
{
    public MainWindow() => InitializeComponent();
}
```

That's it. The window comes up with the LightBlue theme, themed window chrome, and the
named `AccentButton` style.

## 4. Switch themes at runtime

```csharp
private void SwapTheme(string themeName)
{
    var merged = Application.Current.Resources.MergedDictionaries;
    for (int i = merged.Count - 1; i >= 0; i--)
        if (merged[i].Contains("Theme.Name"))
            merged.RemoveAt(i);
    merged.Add(new ResourceDictionary
    {
        Source = new Uri($"pack://application:,,,/WpfThemes;component/styles/themes/{themeName}.xaml")
    });
}
```

See [Themes](03-themes.md) for the full list of theme names and notes on the built-in
`ThemeManager`.

## 5. Show a dialog

```csharp
using WpfThemes.Controls;
using WpfThemes.Controls.Dialogs;

await this.ShowMessageAsync("Heads up", "Saved successfully.");
var name = await this.ShowInputAsync("Name", "What's your name?");
var ctl  = await this.ShowProgressAsync("Working…", "Crunching", isCancelable: true);
ctl.SetProgress(0.42);
await ctl.CloseAsync();
```

All `ShowXxxAsync` are extension methods on `ThemedWindow` — your window must inherit
`ThemedWindow` for them to be available. See [Dialogs](06-dialogs.md).

## 6. Common gotchas

- **`AssemblyName` of behaviors NuGet** is `Microsoft.Xaml.Behaviors`, NOT
  `Microsoft.Xaml.Behaviors.Wpf`. If you write XAML referencing it directly, use
  `xmlns:i="http://schemas.microsoft.com/xaml/behaviors"` (the official URI).
- **`{DynamicResource …}`** for theme-aware bindings; `{StaticResource …}` captures at
  parse time and won't update on theme switch.
- **`ThemedWindow` flyouts** are declared inside the window's `Flyouts` collection — not
  inside the content. See [Controls / Flyout](04-controls.md#flyout).
- **`app.ico`** is registered as `<Resource>` in `WpfThemes.csproj` so the library can
  load it via `pack://application:,,,/WpfThemes;component/app.ico`. If you fork the lib
  and drop the icon, remove the `Uri` reference in `ThemedWindow.cs:927`.
