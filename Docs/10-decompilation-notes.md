# Decompilation notes

Why the source code looks the way it does. Useful when you hit something weird and
wonder "did I write this, or did the decompiler?"

## Origin

The `WpfThemes.dll` (originally `ModPlusStyle.dll`) was an *already compiled* binary
distributed inside the ModPlus runtime. To re-create source we ran ILSpy on the DLL.
ILSpy does **IL → C#**, which loses syntactic information the original compiler had.
This file lists the classes of artifacts we hit and how each was fixed.

## What's IL-correct vs C#-illegal

### 1. Compiler-emitted attributes leaked into source

The C# compiler synthesizes these attributes into the IL to encode language-level
features. The compiler also reserves them; if your source declares them, you get CS8335.

| Attribute                       | Encodes                              |
|---------------------------------|--------------------------------------|
| `[IsReadOnly]`                  | `in`/`ref readonly` parameter or readonly struct |
| `[NullableContext(N)]` / `[Nullable(N)]` | Nullable annotation context        |
| `[RefSafetyRules(11)]`          | C# 11 ref-safety rules                |

**Fix:** strip these attributes from source. We did this in `ComboBoxPopup.cs`,
`BooleanBoxes.cs`, and the assembly-level `[module: RefSafetyRules(11)]`.

### 2. Same name field-and-event collision

WPF convention: a routed event is exposed as both:
- a `static readonly RoutedEvent XEvent` field, and
- an `event Handler X { add { AddHandler(XEvent, value); } remove { … } }`.

In IL these are independent metadata members. The decompiler couldn't always tell which
form the original C# used and sometimes emitted:

```csharp
public static readonly RoutedEvent XEvent;            // field declared
public event Handler X { … }                          // instance event

static C() {
    X = EventManager.RegisterRoutedEvent("X", …);     // ← wrong: X is the EVENT, not the field
}

method() {
    args.RoutedEvent = X;                             // ← wrong, same reason
}
```

**Fix:** assign and reference the field by its real name (`XEvent`). For built-in WPF
events the decompiler dropped the `Event` suffix entirely (e.g. `TextBoxBase.TextChanged`
instead of `TextBoxBase.TextChangedEvent`); same fix applies.

Files where this was fixed: `BadgedEx`, `Flipper`, `Flyout`, `HintProxyFabric`,
`ListBoxAssist`, `MetroThumbContentControl*EventArgs`, `ColorCanvas`, `ColorPicker`,
`Selector`, `MetroContentControl`, `MetroThumbContentControl`, `NumericBox`, `PopupBox`,
`ThemedWindow`, `IgnoreMouseWheelBehavior*`, `TextFieldAssist`.

### 3. Explicit interface event accessors

Events are `add_X` / `remove_X` methods in IL. ILSpy emitted them as standalone methods,
which C# rejects (CS0683) — they have to be in `event` syntax.

```csharp
// Decompiler output (wrong)
void IMetroThumb.add_DragStarted(DragStartedEventHandler value) => base.DragStarted += value;
void IMetroThumb.remove_DragStarted(DragStartedEventHandler value) => base.DragStarted -= value;

// Correct form
event DragStartedEventHandler IMetroThumb.DragStarted
{
    add    { base.DragStarted += value; }
    remove { base.DragStarted -= value; }
}
```

Fixed in `MetroThumb`, `MetroThumbContentControl`.

### 4. WPF BAML codegen duplicated in source

For XAML files with `x:Class`, the WPF build pipeline generates a partial class with
`IComponentConnector`, `InitializeComponent()`, `_CreateDelegate()`, and a `Connect()`
method. The decompiler embedded those into the source `.cs` files. The pipeline
re-generates them on the next build, causing duplicate-member errors.

**Fix:** strip those generated members from the `.cs`, leaving only the partial class
declaration. We did this for `InputDialog`, `MessageDialog`, `ProgressDialog`,
`NumericValues`.

### 5. Cross-hierarchy protected access

`((Behavior)this).OnAttached()` is valid IL but C# (CS1540) rejects access to a
`protected` member through a base-class qualifier — it must be `base.OnAttached()` or
qualified by the derived type.

```csharp
// Decompiler (wrong)
protected override void OnAttached() {
    ((Behavior)this).OnAttached();
}

// Correct
protected override void OnAttached() {
    base.OnAttached();
}
```

Fixed across 8 behavior/action files via regex sweep.

### 6. Identifier collisions from the rename pass

Because we wanted to drop the `ModPlus` brand, we did a bulk substitution `ModPlus → ""`
across every identifier. That collapsed `PART_ModPlusIcon` into `PART_Icon`, which then
collided with an existing `PART_Icon` const in the same file. We caught and merged those
collisions manually.

### 7. Embedded resource vs WPF Resource items

The original csproj declared the embedded `.ico` as `<EmbeddedResource ...>` with a
`LogicalName`, but pack URIs (e.g. `/WpfThemes;component/app.ico`) only resolve against
WPF's resource table (the `<Resource>` MSBuild item). Switching to `<Resource>` fixed
the runtime `IOException`.

### 8. Pack URI mismatches after file moves

After renaming files (`ModPlusWindow.xaml → ThemedWindow.xaml`,
`BaseModPlusDialog.xaml → BaseDialog.xaml`, and moving `NumericValues.xaml` out of an
extraneous `WpfThemes/Styles/` subfolder into the flat `styles/`), pack URIs in code and
in XAML had to be updated. Done via the same bulk substitution.

### 9. Shared resource as element child

`<Viewbox.Child>` requires a UIElement that has exactly one logical parent. The
`NewYearDecorationImage` `Canvas` resource was getting used by both the main window's
template and the second (Flyout demo) window's template, and the second instance failed
with "Specified element is already the logical child of another element."

**Fix:** `x:Shared="False"` on the resource — each lookup returns a fresh copy.

### 10. Languages directory lookup

The original code computed `Languages/` relative to one folder above the assembly
location. That worked in the original ModPlus install layout but fails in `bin/Debug/net48/`.
We updated `LanguageStorage.GetLanguagesDirectory()` to try the side-by-side folder
first, fall back to one level up, and exposed a public `LanguagesDirectory` property so
consumers can override.

## What we did NOT fix (deferred / acceptable)

- 560 CS0649 warnings on unused Win32 interop struct fields. Benign — those fields exist
  to make the struct binary-layout-correct for native interop and are read by Win32
  callbacks even though no managed code assigns them.
- A handful of CS0618 warnings on `Win32Error` (MahApps internal-only marker).
- Local variable names like `modPlusWindow` (camelCase) in some files were preserved by
  the case-sensitive bulk rename. We renamed the ones we noticed (`Flyout.cs`,
  `ThemedWindow.cs`, `DialogCoordinator.cs`, `DialogManager.cs`); a few harmless ones
  may remain. They're private/local and never appear in public API.

## Lessons for future re-renames or feature additions

- Always do `\b…\b` (word-boundary) matches when bulk-renaming identifiers, **and** keep
  a list of identifiers that would collide after stripping a prefix.
- Decompiled code is correct in behavior but its surface form is unstable: don't trust
  the decompiler on attributes, events, or interface implementations — verify against
  the original API shape.
- Keep `Resource` (WPF) vs `EmbeddedResource` (CLR) straight; pack URIs only see the
  former.
- When XAML resources are used as element children (Viewbox.Child, Decorator.Child),
  the resource must be `x:Shared="False"` to be safely reused across instances.
