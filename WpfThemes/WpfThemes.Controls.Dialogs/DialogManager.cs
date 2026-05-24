using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace WpfThemes.Controls.Dialogs
{
	public static class DialogManager
	{
		public static event EventHandler<DialogStateChangedEventArgs> DialogOpened;

		public static event EventHandler<DialogStateChangedEventArgs> DialogClosed;

		public static Task<string> ShowInputAsync(this ThemedWindow window, string title, string message, MetroDialogSettings settings = null, ValidationRule validationRule = null)
		{
			window.Dispatcher.VerifyAccess();
			settings = settings ?? window.MetroDialogOptions;
			return HandleOverlayOnShow(settings, window).ContinueWith((Task _) => window.Dispatcher.Invoke(delegate
			{
				InputDialog dialog = new InputDialog(window, settings)
				{
					Title = title,
					Message = message,
					Input = settings.DefaultText
				};
				SetDialogFontSizes(settings, dialog);
				if (validationRule != null)
				{
					dialog.SetValidationRule(validationRule);
				}
				SizeChangedEventHandler sizeHandler = SetupAndOpenDialog(window, dialog, settings);
				dialog.SizeChangedHandler = sizeHandler;
				return dialog.WaitForLoadAsync().ContinueWith(delegate
				{
					if (DialogManager.DialogOpened != null)
					{
						window.Dispatcher.BeginInvoke((Action)delegate
						{
							DialogManager.DialogOpened(window, new DialogStateChangedEventArgs());
						});
					}
					return dialog.WaitForButtonPressAsync().ContinueWith(delegate(Task<string> y)
					{
						dialog.OnClose();
						if (DialogManager.DialogClosed != null)
						{
							window.Dispatcher.BeginInvoke((Action)delegate
							{
								DialogManager.DialogClosed(window, new DialogStateChangedEventArgs());
							});
						}
						Task task = window.Dispatcher.Invoke(() => dialog._WaitForCloseAsync());
						return task.ContinueWith((Task _) => window.Dispatcher.Invoke(delegate
						{
							window.SizeChanged -= sizeHandler;
							window.RemoveDialog(dialog);
							return HandleOverlayOnHide(settings, window);
						}).ContinueWith((Task _) => y).Unwrap());
					}).Unwrap();
				}).Unwrap()
					.Unwrap();
			})).Unwrap();
		}

		public static Task<MessageDialogResult> ShowMessageAsync(this ThemedWindow window, string title, string message, MessageDialogStyle style = MessageDialogStyle.Affirmative, MetroDialogSettings settings = null)
		{
			window.Dispatcher.VerifyAccess();
			settings = settings ?? window.MetroDialogOptions;
			return HandleOverlayOnShow(settings, window).ContinueWith((Task _) => window.Dispatcher.Invoke(delegate
			{
				MessageDialog dialog = new MessageDialog(window, settings)
				{
					Message = message,
					Title = title,
					ButtonStyle = style
				};
				SetDialogFontSizes(settings, dialog);
				SizeChangedEventHandler sizeHandler = SetupAndOpenDialog(window, dialog, settings);
				dialog.SizeChangedHandler = sizeHandler;
				return dialog.WaitForLoadAsync().ContinueWith(delegate
				{
					if (DialogManager.DialogOpened != null)
					{
						window.Dispatcher.BeginInvoke((Action)delegate
						{
							DialogManager.DialogOpened(window, new DialogStateChangedEventArgs());
						});
					}
					return dialog.WaitForButtonPressAsync().ContinueWith(delegate(Task<MessageDialogResult> y)
					{
						dialog.OnClose();
						if (DialogManager.DialogClosed != null)
						{
							window.Dispatcher.BeginInvoke((Action)delegate
							{
								DialogManager.DialogClosed(window, new DialogStateChangedEventArgs());
							});
						}
						Task task = window.Dispatcher.Invoke(() => dialog._WaitForCloseAsync());
						return task.ContinueWith((Task _) => window.Dispatcher.Invoke(delegate
						{
							window.SizeChanged -= sizeHandler;
							window.RemoveDialog(dialog);
							return HandleOverlayOnHide(settings, window);
						}).ContinueWith((Task _) => y).Unwrap());
					}).Unwrap();
				}).Unwrap()
					.Unwrap();
			})).Unwrap();
		}

		public static Task<ProgressDialogController> ShowProgressAsync(this ThemedWindow window, string title, string message, bool isCancelable = false, MetroDialogSettings settings = null)
		{
			window.Dispatcher.VerifyAccess();
			settings = settings ?? window.MetroDialogOptions;
			return HandleOverlayOnShow(settings, window).ContinueWith((Task _) => window.Dispatcher.Invoke(delegate
			{
				ProgressDialog dialog = new ProgressDialog(window, settings)
				{
					Title = title,
					Message = message,
					IsCancelable = isCancelable
				};
				SetDialogFontSizes(settings, dialog);
				SizeChangedEventHandler sizeHandler = SetupAndOpenDialog(window, dialog, settings);
				dialog.SizeChangedHandler = sizeHandler;
				return dialog.WaitForLoadAsync().ContinueWith(delegate
				{
					if (DialogManager.DialogOpened != null)
					{
						window.Dispatcher.BeginInvoke((Action)delegate
						{
							DialogManager.DialogOpened(window, new DialogStateChangedEventArgs());
						});
					}
					return new ProgressDialogController(dialog, delegate
					{
						dialog.OnClose();
						if (DialogManager.DialogClosed != null)
						{
							window.Dispatcher.BeginInvoke((Action)delegate
							{
								DialogManager.DialogClosed(window, new DialogStateChangedEventArgs());
							});
						}
						Task task = window.Dispatcher.Invoke(() => dialog._WaitForCloseAsync());
						return task.ContinueWith((Task _) => window.Dispatcher.Invoke(delegate
						{
							window.SizeChanged -= sizeHandler;
							window.RemoveDialog(dialog);
							return HandleOverlayOnHide(settings, window);
						})).Unwrap();
					});
				});
			})).Unwrap();
		}

		private static Task HandleOverlayOnHide(MetroDialogSettings settings, ThemedWindow window)
		{
			Task task = null;
			if (!window.ActiveDialogContainer.Children.OfType<BaseDialog>().Any())
			{
				task = ((settings == null || settings.AnimateHide) ? window.HideOverlayAsync() : Task.Factory.StartNew(delegate
				{
					window.Dispatcher.Invoke(window.HideOverlay);
				}));
			}
			else
			{
				TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
				taskCompletionSource.SetResult(null);
				task = taskCompletionSource.Task;
			}
			task.ContinueWith(delegate
			{
				window.Invoke(delegate
				{
					if (window.ActiveDialogContainer.Children.Count == 0)
					{
						window.SetValue(ThemedWindow.IsCloseButtonEnabledWithDialogPropertyKey, true);
						window.RestoreFocus();
					}
					else
					{
						BaseDialog baseDialog = window.ActiveDialogContainer.Children.OfType<BaseDialog>().LastOrDefault();
						MetroDialogSettings metroDialogSettings = ((baseDialog != null) ? baseDialog.DialogSettings : null);
						window.SetValue(ThemedWindow.IsCloseButtonEnabledWithDialogPropertyKey, window.ShowDialogsOverTitleBar || metroDialogSettings == null || metroDialogSettings.OwnerCanCloseWithDialog);
					}
				});
			});
			return task;
		}

		private static Task HandleOverlayOnShow(MetroDialogSettings settings, ThemedWindow window)
		{
			return Task.Factory.StartNew(delegate
			{
				window.Invoke(delegate
				{
					window.SetValue(ThemedWindow.IsCloseButtonEnabledWithDialogPropertyKey, window.ShowDialogsOverTitleBar || settings == null || settings.OwnerCanCloseWithDialog);
				});
			}).ContinueWith((Task _) => window.Invoke(delegate
			{
				if (!window.ActiveDialogContainer.Children.OfType<BaseDialog>().Any())
				{
					return (settings == null || settings.AnimateShow) ? window.ShowOverlayAsync() : Task.Factory.StartNew(delegate
					{
						window.Dispatcher.Invoke(window.ShowOverlay);
					});
				}
				TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
				taskCompletionSource.SetResult(null);
				return taskCompletionSource.Task;
			})).Unwrap();
		}

		public static Task ShowMetroDialogAsync(this ThemedWindow window, BaseDialog dialog, MetroDialogSettings settings = null)
		{
			if (window == null)
			{
				throw new ArgumentNullException("window");
			}
			window.Dispatcher.VerifyAccess();
			if (dialog == null)
			{
				throw new ArgumentNullException("dialog");
			}
			if (window.ActiveDialogContainer.Children.Contains(dialog) || window.InactiveDialogContainer.Children.Contains(dialog))
			{
				throw new InvalidOperationException("The provided dialog is already visible in the specified window.");
			}
			if (settings == null)
			{
				settings = dialog.DialogSettings ?? window.MetroDialogOptions;
			}
			return HandleOverlayOnShow(settings, window).ContinueWith((Task _) => window.Dispatcher.Invoke(delegate
			{
				SetDialogFontSizes(settings, dialog);
				SizeChangedEventHandler sizeChangedHandler = SetupAndOpenDialog(window, dialog, settings);
				dialog.SizeChangedHandler = sizeChangedHandler;
				return dialog.WaitForLoadAsync().ContinueWith(delegate
				{
					dialog.OnShown();
					if (DialogManager.DialogOpened != null)
					{
						window.Dispatcher.BeginInvoke((Action)delegate
						{
							DialogManager.DialogOpened(window, new DialogStateChangedEventArgs());
						});
					}
				});
			})).Unwrap();
		}

		public static Task<TDialog> ShowMetroDialogAsync<TDialog>(this ThemedWindow window, MetroDialogSettings settings = null) where TDialog : BaseDialog
		{
			if (window == null)
			{
				throw new ArgumentNullException("window");
			}
			window.Dispatcher.VerifyAccess();
			TDialog dialog = (TDialog)Activator.CreateInstance(typeof(TDialog), window, settings);
			return HandleOverlayOnShow(dialog.DialogSettings, window).ContinueWith((Task _) => window.Dispatcher.Invoke(delegate
			{
				SetDialogFontSizes(dialog.DialogSettings, dialog);
				SizeChangedEventHandler sizeChangedHandler = SetupAndOpenDialog(window, dialog, settings);
				dialog.SizeChangedHandler = sizeChangedHandler;
				return dialog.WaitForLoadAsync().ContinueWith(delegate
				{
					dialog.OnShown();
					if (DialogManager.DialogOpened != null)
					{
						window.Dispatcher.BeginInvoke((Action)delegate
						{
							DialogManager.DialogOpened(window, new DialogStateChangedEventArgs());
						});
					}
				}).ContinueWith((Task _) => dialog);
			})).Unwrap();
		}

		public static Task HideMetroDialogAsync(this ThemedWindow window, BaseDialog dialog, MetroDialogSettings settings = null)
		{
			window.Dispatcher.VerifyAccess();
			if (!window.ActiveDialogContainer.Children.Contains(dialog) && !window.InactiveDialogContainer.Children.Contains(dialog))
			{
				throw new InvalidOperationException("The provided dialog is not visible in the specified window.");
			}
			window.SizeChanged -= dialog.SizeChangedHandler;
			dialog.OnClose();
			Task task = window.Dispatcher.Invoke((Func<Task>)dialog._WaitForCloseAsync);
			return task.ContinueWith(delegate
			{
				if (DialogManager.DialogClosed != null)
				{
					window.Dispatcher.BeginInvoke((Action)delegate
					{
						DialogManager.DialogClosed(window, new DialogStateChangedEventArgs());
					});
				}
				return window.Dispatcher.Invoke(delegate
				{
					window.RemoveDialog(dialog);
					settings = settings ?? dialog.DialogSettings ?? window.MetroDialogOptions;
					return HandleOverlayOnHide(settings, window);
				});
			}).Unwrap();
		}

		public static Task<TDialog> GetCurrentDialogAsync<TDialog>(this ThemedWindow window) where TDialog : BaseDialog
		{
			window.Dispatcher.VerifyAccess();
			TaskCompletionSource<TDialog> t = new TaskCompletionSource<TDialog>();
			window.Dispatcher.Invoke(delegate
			{
				Grid dialogContainer = window.ActiveDialogContainer;
				TDialog result = ((dialogContainer != null) ? dialogContainer.Children.OfType<TDialog>().LastOrDefault() : null);
				t.TrySetResult(result);
			});
			return t.Task;
		}

		private static SizeChangedEventHandler SetupAndOpenDialog(ThemedWindow window, BaseDialog dialog, MetroDialogSettings settings)
		{
			int heightFactor = ((settings != null && settings.FullHeight) ? 1 : 6);
			dialog.SetValue(Panel.ZIndexProperty, (int)window.OverlayBox.GetValue(Panel.ZIndexProperty) + 1);
			dialog.MinHeight = window.ActualHeight / (double)heightFactor;
			dialog.MaxHeight = window.ActualHeight;
			SizeChangedEventHandler sizeChangedEventHandler = delegate
			{
				dialog.MinHeight = window.ActualHeight / (double)heightFactor;
				dialog.MaxHeight = window.ActualHeight;
			};
			window.SizeChanged += sizeChangedEventHandler;
			window.AddDialog(dialog);
			dialog.OnShown();
			return sizeChangedEventHandler;
		}

		private static void AddDialog(this ThemedWindow window, BaseDialog dialog)
		{
			window.StoreFocus();
			UIElement uIElement = window.ActiveDialogContainer.Children.Cast<UIElement>().SingleOrDefault();
			if (uIElement != null)
			{
				window.ActiveDialogContainer.Children.Remove(uIElement);
				window.InactiveDialogContainer.Children.Add(uIElement);
			}
			window.ActiveDialogContainer.Children.Add(dialog);
			window.SetValue(ThemedWindow.IsAnyDialogOpenPropertyKey, true);
		}

		private static void RemoveDialog(this ThemedWindow window, BaseDialog dialog)
		{
			if (window.ActiveDialogContainer.Children.Contains(dialog))
			{
				window.ActiveDialogContainer.Children.Remove(dialog);
				UIElement uIElement = window.InactiveDialogContainer.Children.Cast<UIElement>().LastOrDefault();
				if (uIElement != null)
				{
					window.InactiveDialogContainer.Children.Remove(uIElement);
					window.ActiveDialogContainer.Children.Add(uIElement);
				}
			}
			else
			{
				window.InactiveDialogContainer.Children.Remove(dialog);
			}
			window.SetValue(ThemedWindow.IsAnyDialogOpenPropertyKey, window.ActiveDialogContainer.Children.Count > 0);
		}

		public static BaseDialog ShowDialogExternally(this BaseDialog dialog)
		{
			Window window = SetupExternalDialogWindow(dialog);
			dialog.OnShown();
			window.Show();
			return dialog;
		}

		public static BaseDialog ShowModalDialogExternally(this BaseDialog dialog)
		{
			Window window = SetupExternalDialogWindow(dialog);
			dialog.OnShown();
			window.ShowDialog();
			return dialog;
		}

		private static Window CreateExternalWindow()
		{
			return new ThemedWindow
			{
				ShowInTaskbar = false,
				ShowActivated = true,
				Topmost = true,
				ResizeMode = ResizeMode.NoResize,
				WindowStyle = WindowStyle.None,
				WindowStartupLocation = WindowStartupLocation.CenterScreen,
				ShowTitleBar = false,
				ShowCloseButton = false,
				WindowTransitionsEnabled = false
			};
		}

		private static Window SetupExternalDialogWindow(BaseDialog dialog)
		{
			Window win = CreateExternalWindow();
			win.Width = SystemParameters.PrimaryScreenWidth;
			win.MinHeight = SystemParameters.PrimaryScreenHeight / 4.0;
			win.SizeToContent = SizeToContent.Height;
			dialog.ParentDialogWindow = win;
			win.Content = dialog;
			EventHandler closedHandler = null;
			closedHandler = delegate
			{
				win.Closed -= closedHandler;
				dialog.ParentDialogWindow = null;
				win.Content = null;
			};
			win.Closed += closedHandler;
			return win;
		}

		private static Window CreateModalExternalWindow(ThemedWindow window)
		{
			Window window2 = CreateExternalWindow();
			window2.Owner = window;
			window2.Topmost = false;
			window2.WindowStartupLocation = WindowStartupLocation.CenterOwner;
			window2.Width = window.ActualWidth;
			window2.MaxHeight = window.ActualHeight;
			window2.SizeToContent = SizeToContent.Height;
			return window2;
		}

		public static string ShowModalInputExternal(this ThemedWindow window, string title, string message, MetroDialogSettings settings = null)
		{
			Window win = CreateModalExternalWindow(window);
			settings = settings ?? window.MetroDialogOptions;
			InputDialog inputDialog = new InputDialog(window, settings)
			{
				Message = message,
				Title = title,
				Input = settings.DefaultText
			};
			SetDialogFontSizes(settings, inputDialog);
			win.Content = inputDialog;
			string result = null;
			inputDialog.WaitForButtonPressAsync().ContinueWith(delegate(Task<string> task)
			{
				result = task.Result;
				win.Invoke(win.Close);
			});
			HandleOverlayOnShow(settings, window);
			win.ShowDialog();
			HandleOverlayOnHide(settings, window);
			return result;
		}

		public static MessageDialogResult ShowModalMessageExternal(this ThemedWindow window, string title, string message, MessageDialogStyle style = MessageDialogStyle.Affirmative, MetroDialogSettings settings = null)
		{
			Window win = CreateModalExternalWindow(window);
			settings = settings ?? window.MetroDialogOptions;
			MessageDialog messageDialog = new MessageDialog(window, settings)
			{
				Message = message,
				Title = title,
				ButtonStyle = style
			};
			SetDialogFontSizes(settings, messageDialog);
			win.Content = messageDialog;
			MessageDialogResult result = MessageDialogResult.Affirmative;
			messageDialog.WaitForButtonPressAsync().ContinueWith(delegate(Task<MessageDialogResult> task)
			{
				result = task.Result;
				win.Invoke(win.Close);
			});
			HandleOverlayOnShow(settings, window);
			win.ShowDialog();
			HandleOverlayOnHide(settings, window);
			return result;
		}

		private static void SetDialogFontSizes(MetroDialogSettings settings, BaseDialog dialog)
		{
			if (settings != null)
			{
				if (!double.IsNaN(settings.DialogTitleFontSize))
				{
					dialog.DialogTitleFontSize = settings.DialogTitleFontSize;
				}
				if (!double.IsNaN(settings.DialogMessageFontSize))
				{
					dialog.DialogMessageFontSize = settings.DialogMessageFontSize;
				}
			}
		}
	}
}
