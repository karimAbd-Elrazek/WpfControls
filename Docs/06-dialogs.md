# Dialogs

Namespace `WpfThemes.Controls.Dialogs`. Dialogs are async, in-window (no separate window
shown), and styled by the active theme. They attach to a `ThemedWindow` so the host must
be a `ThemedWindow` instance.

## DialogManager — extension methods on `ThemedWindow`

```csharp
public static Task<MessageDialogResult>     ShowMessageAsync(this ThemedWindow win, string title, string message, MessageDialogStyle style = MessageDialogStyle.Affirmative, MetroDialogSettings settings = null);
public static Task<string>                  ShowInputAsync(this ThemedWindow win, string title, string message, MetroDialogSettings settings = null, ValidationRule validationRule = null);
public static Task<ProgressDialogController> ShowProgressAsync(this ThemedWindow win, string title, string message, bool isCancelable = false, MetroDialogSettings settings = null);
public static Task                          ShowMetroDialogAsync(this ThemedWindow win, BaseDialog dialog, MetroDialogSettings settings = null);
public static Task<TDialog>                 ShowMetroDialogAsync<TDialog>(this ThemedWindow win, MetroDialogSettings settings = null) where TDialog : BaseDialog;
public static Task                          HideMetroDialogAsync(this ThemedWindow win, BaseDialog dialog, MetroDialogSettings settings = null);
public static Task<TDialog>                 GetCurrentDialogAsync<TDialog>(this ThemedWindow win) where TDialog : BaseDialog;
public static event EventHandler<DialogStateChangedEventArgs> DialogOpened;
public static event EventHandler<DialogStateChangedEventArgs> DialogClosed;
```

`MessageDialogStyle`: `Affirmative`, `AffirmativeAndNegative`, `AffirmativeAndNegativeAndSingleAuxiliary`, `AffirmativeAndNegativeAndDoubleAuxiliary`.
`MessageDialogResult`: `Affirmative`, `Negative`, `FirstAuxiliary`, `SecondAuxiliary`, `Canceled`.

### Usage

```csharp
// From inside a ThemedWindow code-behind:

// Plain message
await this.ShowMessageAsync("Heads up", "Saved successfully.");

// Yes/No confirmation
var r = await this.ShowMessageAsync("Confirm", "Delete all?", MessageDialogStyle.AffirmativeAndNegative);
if (r == MessageDialogResult.Affirmative) { … }

// Input prompt
var name = await this.ShowInputAsync("Name", "What's your name?");
if (name != null) { /* not cancelled */ }

// Progress
var ctl = await this.ShowProgressAsync("Working…", "Doing things…", isCancelable: true);
for (int i = 0; i <= 100 && !ctl.IsCanceled; i += 5)
{
    ctl.SetProgress(i / 100.0);
    ctl.SetMessage($"Step {i}/100");
    await Task.Delay(100);
}
await ctl.CloseAsync();
```

If you're outside a `ThemedWindow` (e.g., a view-model or a `UserControl`):

```csharp
var win = Window.GetWindow(this) as ThemedWindow;
if (win != null)
    await win.ShowMessageAsync("Heads up", "…");
```

## MetroDialogSettings

```csharp
var settings = new MetroDialogSettings
{
    AffirmativeButtonText = "Yes",
    NegativeButtonText    = "No",
    FirstAuxiliaryButtonText  = "Maybe",
    SecondAuxiliaryButtonText = "Later",
    ColorScheme = MetroDialogColorScheme.Accented,
    AnimateShow = true,
    AnimateHide = true,
    MaximumBodyHeight = 240,
    DefaultText = "Initial input",
    CustomResourceDictionary = null,
    DialogTitleFontSize = 28,
    DialogMessageFontSize = 14,
    DialogButtonFontSize = 14,
    OwnerCanCloseWithDialog = false,
    CancellationToken = CancellationToken.None,
};
await this.ShowMessageAsync("Title", "Message", MessageDialogStyle.AffirmativeAndNegative, settings);
```

## ProgressDialogController

Returned by `ShowProgressAsync`. Methods:

```csharp
void   SetProgress(double value);          // 0..1; -1 = indeterminate
void   SetIndeterminate();
void   SetMessage(string message);
void   SetTitle(string title);
void   SetCancelable(bool value);
Task   CloseAsync();

bool   IsCanceled  { get; }                // true after user clicked Cancel
bool   IsOpen      { get; }
```

## Custom dialogs

`CustomDialog : BaseDialog` lets you host arbitrary content:

```csharp
public class MyDialog : CustomDialog
{
    public MyDialog() { Content = new MyDialogView(); }
}

await this.ShowMetroDialogAsync(new MyDialog());
// later:
await this.HideMetroDialogAsync(myDialog);
```

Or via the generic helper:
```csharp
var d = await this.ShowMetroDialogAsync<MyDialog>();
// …
await this.HideMetroDialogAsync(d);
```

## DialogCoordinator (MVVM-friendly)

`WpfThemes.Controls.Dialogs.DialogCoordinator` implements `IDialogCoordinator` and routes
dialog requests through `DialogParticipation`. Set
`DialogParticipation.SetRegister(window, viewModel)` and inject `IDialogCoordinator` into
your view models:

```csharp
public class MyViewModel
{
    private readonly IDialogCoordinator _dialogs;
    public MyViewModel(IDialogCoordinator dialogs) => _dialogs = dialogs;

    public async Task SaveAsync()
    {
        var name = await _dialogs.ShowInputAsync(this, "Name", "Enter a name");
        // …
    }
}
```

```xml
<controls:ThemedWindow … xmlns:dialogs="clr-namespace:WpfThemes.Controls.Dialogs;assembly=WpfThemes"
                          dialogs:DialogParticipation.Register="{Binding}">
    …
</controls:ThemedWindow>
```

## Built-in dialog XAMLs

Have `x:Class` and live under `WpfThemes/Controls/Dialogs/`:
- `InputDialog.xaml` + `InputDialog.cs`
- `MessageDialog.xaml` + `MessageDialog.cs`
- `ProgressDialog.xaml` + `ProgressDialog.cs`

The base template (`themes/dialogs/basedialog.xaml`) defines the chrome shared by all
dialog implementations.
