# Themes

## Built-in themes (34)

Names below are the `Theme.Name` (also the filename without `.xaml`).

| Light themes      | Dark themes      | Other / branded     |
|-------------------|------------------|---------------------|
| AutodeskLight     | AutodeskDark     | Monochrome          |
| LightBlue         | DarkDeepOrange   | CornflowerBlue      |
| LightBlueGray     | DarkMatrix       | GrayAutocad         |
| LightCarnation    | DarkPink         | GrayAutocadInverse  |
| LightIndigo       | DarkRed          | Midnight            |
| LightGreen        | DarkWindows11    | PowderAmaranth      |
| LightPurple       | BlackBlue        | Renga               |
| LightRed          | BlackGreen       | SoftBlue            |
| LightStrict       | BlackOrange      | WhiteBlue           |
| LightValencia     | BlackWhite       | WhiteCyan           |
| LightWindows11    |                  | WhiteDeepOrange     |
|                   |                  | WhiteLime           |
|                   |                  | WhitePurple         |

Pack URIs:
`pack://application:,,,/WpfThemes;component/styles/themes/<Name>.xaml`

## Theme dictionary contract

Every theme dict carries these keys:

| Key                          | Type           | Purpose                                            |
|------------------------------|----------------|----------------------------------------------------|
| `Theme.Name`                 | `string`       | Identifier (matches filename)                      |
| `Theme.DisplayName`          | `string`       | UI label                                           |
| `Theme.IsDark`               | `bool`         | Hint for consumers (e.g. status-bar color choice)  |
| `AccentColor` … (many)       | `Color`        | Theme-specific palette                             |
| `AccentColorBrush` … (52)    | `SolidColorBrush` (Frozen) | Brushes derived from the colors above  |
| `WindowBackgroundColor` / `…Brush` | Color/Brush | Used by ThemedWindow                            |
| `BlackColor` / `BlackBrush` etc. | Color/Brush | Foregrounds                                      |

Important: each theme dict is **self-contained**. The 52 brushes are baked into the file
(not inherited from Colors.xaml). That's why swapping the theme replaces every brush.

## ThemeManager API

```csharp
using WpfThemes;

IEnumerable<Theme> all = ThemeManager.Themes;
Theme t = ThemeManager.GetTheme("LightBlue");

// Detect what's currently active
Theme cur = ThemeManager.DetectTheme();              // app-level
Theme cur2 = ThemeManager.DetectTheme(myWindow);

// Change theme
ThemeManager.ChangeTheme(Application.Current, "DarkRed");
ThemeManager.ChangeTheme(Application.Current, theme);
ThemeManager.ChangeTheme(myWindow, "DarkRed");
ThemeManager.ChangeTheme(myDictionary, theme);

// Add a theme not bundled with the assembly
ThemeManager.AddTheme(new Uri("pack://application:,,,/Acme;component/Themes/Acme.xaml"));

// Be notified of changes
ThemeManager.IsThemeChanged += (s, args) => { /* args.OldTheme / args.NewTheme */ };
```

### Switching themes at runtime (correct two-step pattern)

> **Why two steps are needed.** `ThemedWindow.OnInitialized` calls
> `SetThemeForWindow` → `ThemeManager.ChangeTheme(base.Resources, theme, false)`, which
> uses `ApplyResourceDictionary` to **copy every theme key directly into
> `Window.Resources` at the top level** (not as a merged dictionary). Once that's done,
> `DynamicResource` lookups inside the window hit those baked-in copies first and **ignore
> any changes made at the application level**. So a single app-level swap looks like a
> no-op visually — even though `Application.Current.TryFindResource("AccentColorBrush")`
> returns the new color.
>
> You must update **both** scopes: app-level (for app-scoped lookups and any non-themed
> child windows that inherit) **and** every open `ThemedWindow` (to overwrite its baked-in
> keys).

The demo uses this pattern:

```csharp
private void SwapTheme(WpfThemes.Theme theme)
{
    // 1) App scope: replace the merged theme dictionary.
    var merged = Application.Current.Resources.MergedDictionaries;
    for (int i = merged.Count - 1; i >= 0; i--)
        if (merged[i].Contains("Theme.Name"))
            merged.RemoveAt(i);
    merged.Add(new ResourceDictionary
    {
        Source = new Uri($"pack://application:,,,/WpfThemes;component/styles/themes/{theme.Name}.xaml")
    });

    // 2) Window scope: overwrite the theme keys ThemedWindow baked into Window.Resources
    //    at construction time. Repeat for every open ThemedWindow.
    WpfThemes.ThemeManager.ChangeTheme(this, theme);
}
```

For multiple windows, refresh each one:

```csharp
foreach (Window w in Application.Current.Windows)
    if (w is WpfThemes.Controls.ThemedWindow)
        WpfThemes.ThemeManager.ChangeTheme(w, theme);
```

#### What about `ThemeManager.ChangeTheme(Application.Current, theme)`?

That overload swaps the merged theme dictionary on `Application.Resources` (so step 1 is
covered), but it does **not** touch any `ThemedWindow`'s baked-in copies — you still need
step 2 per window. The demo uses the manual merged-dict swap in step 1 because it's
independent of how the app's resource graph happens to be laid out (e.g. whether a theme
dict already exists at app scope or only inside `controls.xaml`).

## Theme class

```csharp
namespace WpfThemes;

public class Theme
{
    public string Name { get; }
    public string DisplayName { get; }
    public bool   IsDark { get; }
    public ResourceDictionary Resources { get; }
    public SolidColorBrush ShowcaseBrush { get; }            // AccentColorBrush
    public SolidColorBrush ShowCaseBackgroundBrush { get; }  // WindowBackgroundColorBrush

    public Theme(Uri resourceAddress);                       // load from pack URI
    public Theme(ResourceDictionary dict);                   // wrap an existing dict
}
```

`ShowcaseBrush` / `ShowCaseBackgroundBrush` are handy for theme-picker UIs to render a
swatch.

## Custom themes

1. Copy any existing theme XAML (e.g. `styles/themes/lightblue.xaml`) into your own project
   or into `WpfThemes/styles/themes/`.
2. Change `Theme.Name`, `Theme.DisplayName`, `Theme.IsDark`, and all `*Color` values.
3. To register at runtime: `ThemeManager.AddTheme(new Uri("pack://…/MyTheme.xaml"));`.
4. Swap to it via the same merged-dict manipulation as built-in themes.

## Theme change event

```csharp
ThemeManager.IsThemeChanged += (sender, e) =>
{
    Debug.WriteLine($"{e.OldTheme?.Name} → {e.NewTheme.Name}");
    // ResourceDictionary that fired:   e.Resources
};
```

Fired by the library's `ChangeTheme` method. The two-step demo pattern above already
fires it from step 2 (`ThemeManager.ChangeTheme(window, theme)` calls
`OnThemeChanged` internally). If you skip step 2 and only swap at app scope, you must
raise the event yourself with
`ThemeManager.ChangeTheme(resources, theme, riseEvent: true)`.
