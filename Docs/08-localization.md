# Localization library

Standalone `net48` class library used by WpfThemes for the few strings that need to be
localized (currently: the themed TextBox/RichTextBox context menu — Cut/Copy/Paste).

Originally based on the `ModPlus.Languages` decompile but with all `ModPlus` identifiers
renamed to `Localization` and the XML root renamed accordingly. The library is generic
enough to be reused by any app that wants registry- + filesystem-driven UI strings.

## XML format

Language files live in `Localization/Languages/*.xml`. Each is a flat per-language file
with `<Localization Name="..." Version="...">` as root:

```xml
<?xml version="1.0" encoding="utf-8"?>
<Localization Name="en-US" Version="1.0">
  <AutocadDlls LocalName="Working libraries">
    <close>Close</close>
    <bb>ByBlock</bb>
  </AutocadDlls>

  <YourSection LocalName="Display name of this section">
    <ok>OK</ok>
    <cancel>Cancel</cancel>
  </YourSection>
</Localization>
```

A consumer reads `YourSection/ok` to get `"OK"` in the current language.

## Public API — `Localization.LanguageStorage`

```csharp
namespace Localization;

public static class LanguageStorage
{
    // Override to point at a custom Languages folder.
    // If unset, falls back to a "Languages" sub-folder next to the assembly
    // (or one level up — legacy layout).
    public static string LanguagesDirectory { get; set; }

    // Get a leaf value: <Localization>/<nodeName>/<key>
    public static string GetItem(string nodeName, string key);

    // Get an attribute value: <Localization>/<nodeName attributeName="…" />
    public static string GetAttributeValue(string nodeName, string attributeName);

    // Get a "split" XmlDocument containing just the requested node — useful for
    // efficient parsing of a subset (caches per language).
    public static XmlDocument GetLanguageDocument(string xPath);

    // Caches; cleared on first miss.
    public static readonly Dictionary<string, XmlDocument> FullDocuments;
    public static readonly Dictionary<string, Dictionary<string, XmlDocument>> SeparatedDocuments;
}
```

The convention is `LanguageStorage.GetItem("Section", "key")` and the returned value has
HTML escape sequences (`&lt;`, `&qout;`) and `\n` re-expanded back to characters.

## Current language detection

Order:
1. Registry: `HKEY_CURRENT_USER\Software\Localization\CurrentLanguage` (string).
2. If that registry value is empty/missing, fall back to
   `CultureInfo.InstalledUICulture.Name` (e.g. `en-US`) if a matching XML exists.
3. Otherwise fall back to `"ru-RU"` (kept for compatibility with original library; you
   can edit `LanguageStorage.GetCurrentLanguage` if you want a different fallback).

## Languages directory resolution

`LanguagesDirectory.get` returns the first existing folder:
1. `<assembly-dir>/Languages` (the modern, side-by-side layout — used by the demo).
2. `<assembly-dir>/../Languages` (legacy ModPlus layout).
3. Falls back to the path it computed even if not yet present.

Set `LanguagesDirectory = "C:\\MyApp\\strings"` explicitly to override.

## Built-in language files

Converted from the original ModPlus distribution:

| Locale  | File           |
|---------|----------------|
| German  | `de-DE.xml`    |
| English | `en-US.xml`    |
| Spanish | `es-ES.xml`    |
| Russian | `ru-RU.xml`    |
| Ukrainian | `uk-UA.xml`  |

The root element in each file is `<Localization>` (renamed from the original `<ModPlus>`).
Keep this name consistent with `LanguageStorage` — if you change one you must change the
other.

## Wiring it into a consumer project

```xml
<!-- YourApp.csproj -->
<ProjectReference Include="..\Localization\Localization.csproj" />
<ItemGroup>
  <!-- Make Languages/ available next to the EXE so LanguageStorage can find it. -->
  <Content Include="..\Localization\Languages\*.xml">
    <Link>Languages\%(Filename)%(Extension)</Link>
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </Content>
</ItemGroup>
```

If you set `LanguagesDirectory` programmatically, you can put the XMLs anywhere.

## Where WpfThemes uses it

Only one converter relies on Localization:
`WpfThemes.Converters.TextBoxContextMenuLocalizationConverter`. It calls
`LanguageStorage.GetItem("EditCommands", "<key>")` to get the localized labels for the
themed `TextBox`/`RichTextBox` context menu items. If you don't ship the language files
at all, the converter will throw — either:
- Provide language XMLs with a `<EditCommands>` section, OR
- Replace the converter with a passthrough/static string converter for your app.

## Add a new language

1. Copy `en-US.xml` to `xx-XX.xml`.
2. Translate values; keep keys identical.
3. Add as `<Content>` in the consumer's csproj (or it'll be auto-included if you place it
   in `Localization/Languages/` before the next build).
4. Set the registry value (or `LanguageStorage.LanguagesDirectory + CurrentLanguage`) to
   pick it up.

## Add a new section

Edit each `*.xml`, add the new section at the top level under `<Localization>`:

```xml
<Greetings LocalName="Greetings">
    <hello>Hello</hello>
    <bye>Goodbye</bye>
</Greetings>
```

Then in code:

```csharp
string s = Localization.LanguageStorage.GetItem("Greetings", "hello");
```
