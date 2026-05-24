using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using ControlzEx;

namespace WpfThemes.Controls.Dialogs
{
	public partial class MessageDialog : BaseDialog
	{
		public static readonly DependencyProperty MessageProperty = DependencyProperty.Register("Message", typeof(string), typeof(MessageDialog), new PropertyMetadata((object)null));

		public static readonly DependencyProperty AffirmativeButtonTextProperty = DependencyProperty.Register("AffirmativeButtonText", typeof(string), typeof(MessageDialog), new PropertyMetadata("OK"));

		public static readonly DependencyProperty NegativeButtonTextProperty = DependencyProperty.Register("NegativeButtonText", typeof(string), typeof(MessageDialog), new PropertyMetadata("Cancel"));

		public static readonly DependencyProperty FirstAuxiliaryButtonTextProperty = DependencyProperty.Register("FirstAuxiliaryButtonText", typeof(string), typeof(MessageDialog), new PropertyMetadata("Cancel"));

		public static readonly DependencyProperty SecondAuxiliaryButtonTextProperty = DependencyProperty.Register("SecondAuxiliaryButtonText", typeof(string), typeof(MessageDialog), new PropertyMetadata("Cancel"));

		public static readonly DependencyProperty ButtonStyleProperty = DependencyProperty.Register("ButtonStyle", typeof(MessageDialogStyle), typeof(MessageDialog), new PropertyMetadata(MessageDialogStyle.Affirmative, ButtonStylePropertyChangedCallback));

		public MessageDialogStyle ButtonStyle
		{
			get
			{
				return (MessageDialogStyle)GetValue(ButtonStyleProperty);
			}
			set
			{
				SetValue(ButtonStyleProperty, value);
			}
		}

		public string Message
		{
			get
			{
				return (string)GetValue(MessageProperty);
			}
			set
			{
				SetValue(MessageProperty, value);
			}
		}

		public string AffirmativeButtonText
		{
			get
			{
				return (string)GetValue(AffirmativeButtonTextProperty);
			}
			set
			{
				SetValue(AffirmativeButtonTextProperty, value);
			}
		}

		public string NegativeButtonText
		{
			get
			{
				return (string)GetValue(NegativeButtonTextProperty);
			}
			set
			{
				SetValue(NegativeButtonTextProperty, value);
			}
		}

		public string FirstAuxiliaryButtonText
		{
			get
			{
				return (string)GetValue(FirstAuxiliaryButtonTextProperty);
			}
			set
			{
				SetValue(FirstAuxiliaryButtonTextProperty, value);
			}
		}

		public string SecondAuxiliaryButtonText
		{
			get
			{
				return (string)GetValue(SecondAuxiliaryButtonTextProperty);
			}
			set
			{
				SetValue(SecondAuxiliaryButtonTextProperty, value);
			}
		}

		internal MessageDialog()
			: this(null)
		{
		}

		internal MessageDialog(ThemedWindow parentWindow)
			: this(parentWindow, null)
		{
		}

		internal MessageDialog(ThemedWindow parentWindow, MetroDialogSettings settings)
			: base(parentWindow, settings)
		{
			InitializeComponent();
			PART_MessageScrollViewer.Height = base.DialogSettings.MaximumBodyHeight;
		}

		internal Task<MessageDialogResult> WaitForButtonPressAsync()
		{
			base.Dispatcher.BeginInvoke((Action)delegate
			{
				Focus();
				MessageDialogResult messageDialogResult = base.DialogSettings.DefaultButtonFocus;
				if (!IsApplicable(messageDialogResult))
				{
					messageDialogResult = ((ButtonStyle == MessageDialogStyle.Affirmative) ? MessageDialogResult.Affirmative : MessageDialogResult.Negative);
				}
				switch (messageDialogResult)
				{
				case MessageDialogResult.Affirmative:
					KeyboardNavigationEx.Focus(PART_AffirmativeButton);
					break;
				case MessageDialogResult.Negative:
					KeyboardNavigationEx.Focus(PART_NegativeButton);
					break;
				case MessageDialogResult.FirstAuxiliary:
					KeyboardNavigationEx.Focus(PART_FirstAuxiliaryButton);
					break;
				case MessageDialogResult.SecondAuxiliary:
					KeyboardNavigationEx.Focus(PART_SecondAuxiliaryButton);
					break;
				}
			});
			TaskCompletionSource<MessageDialogResult> tcs = new TaskCompletionSource<MessageDialogResult>();
			RoutedEventHandler negativeHandler = null;
			KeyEventHandler negativeKeyHandler = null;
			RoutedEventHandler affirmativeHandler = null;
			KeyEventHandler affirmativeKeyHandler = null;
			RoutedEventHandler firstAuxHandler = null;
			KeyEventHandler firstAuxKeyHandler = null;
			RoutedEventHandler secondAuxHandler = null;
			KeyEventHandler secondAuxKeyHandler = null;
			KeyEventHandler escapeKeyHandler = null;
			Action cleanUpHandlers = null;
			CancellationTokenRegistration cancellationTokenRegistration = base.DialogSettings.CancellationToken.Register(delegate
			{
				Action action = cleanUpHandlers;
				if (action != null)
				{
					action();
				}
				tcs.TrySetResult((ButtonStyle == MessageDialogStyle.Affirmative) ? MessageDialogResult.Affirmative : MessageDialogResult.Negative);
			});
			cleanUpHandlers = delegate
			{
				PART_NegativeButton.Click -= negativeHandler;
				PART_AffirmativeButton.Click -= affirmativeHandler;
				PART_FirstAuxiliaryButton.Click -= firstAuxHandler;
				PART_SecondAuxiliaryButton.Click -= secondAuxHandler;
				PART_NegativeButton.KeyDown -= negativeKeyHandler;
				PART_AffirmativeButton.KeyDown -= affirmativeKeyHandler;
				PART_FirstAuxiliaryButton.KeyDown -= firstAuxKeyHandler;
				PART_SecondAuxiliaryButton.KeyDown -= secondAuxKeyHandler;
				base.KeyDown -= escapeKeyHandler;
				cancellationTokenRegistration.Dispose();
			};
			negativeKeyHandler = delegate(object _, KeyEventArgs e)
			{
				if (e.Key == Key.Return)
				{
					cleanUpHandlers();
					tcs.TrySetResult(MessageDialogResult.Negative);
				}
			};
			affirmativeKeyHandler = delegate(object _, KeyEventArgs e)
			{
				if (e.Key == Key.Return)
				{
					cleanUpHandlers();
					tcs.TrySetResult(MessageDialogResult.Affirmative);
				}
			};
			firstAuxKeyHandler = delegate(object _, KeyEventArgs e)
			{
				if (e.Key == Key.Return)
				{
					cleanUpHandlers();
					tcs.TrySetResult(MessageDialogResult.FirstAuxiliary);
				}
			};
			secondAuxKeyHandler = delegate(object _, KeyEventArgs e)
			{
				if (e.Key == Key.Return)
				{
					cleanUpHandlers();
					tcs.TrySetResult(MessageDialogResult.SecondAuxiliary);
				}
			};
			negativeHandler = delegate(object _, RoutedEventArgs e)
			{
				cleanUpHandlers();
				tcs.TrySetResult(MessageDialogResult.Negative);
				e.Handled = true;
			};
			affirmativeHandler = delegate(object _, RoutedEventArgs e)
			{
				cleanUpHandlers();
				tcs.TrySetResult(MessageDialogResult.Affirmative);
				e.Handled = true;
			};
			firstAuxHandler = delegate(object _, RoutedEventArgs e)
			{
				cleanUpHandlers();
				tcs.TrySetResult(MessageDialogResult.FirstAuxiliary);
				e.Handled = true;
			};
			secondAuxHandler = delegate(object _, RoutedEventArgs e)
			{
				cleanUpHandlers();
				tcs.TrySetResult(MessageDialogResult.SecondAuxiliary);
				e.Handled = true;
			};
			escapeKeyHandler = delegate(object _, KeyEventArgs e)
			{
				if (e.Key == Key.Escape)
				{
					cleanUpHandlers();
					tcs.TrySetResult((MessageDialogResult)(((int?)base.DialogSettings.DialogResultOnCancel) ?? ((ButtonStyle == MessageDialogStyle.Affirmative) ? 1 : 0)));
				}
				else if (e.Key == Key.Return)
				{
					cleanUpHandlers();
					tcs.TrySetResult(MessageDialogResult.Affirmative);
				}
			};
			PART_NegativeButton.KeyDown += negativeKeyHandler;
			PART_AffirmativeButton.KeyDown += affirmativeKeyHandler;
			PART_FirstAuxiliaryButton.KeyDown += firstAuxKeyHandler;
			PART_SecondAuxiliaryButton.KeyDown += secondAuxKeyHandler;
			PART_NegativeButton.Click += negativeHandler;
			PART_AffirmativeButton.Click += affirmativeHandler;
			PART_FirstAuxiliaryButton.Click += firstAuxHandler;
			PART_SecondAuxiliaryButton.Click += secondAuxHandler;
			base.KeyDown += escapeKeyHandler;
			return tcs.Task;
		}

		private static void ButtonStylePropertyChangedCallback(DependencyObject s, DependencyPropertyChangedEventArgs e)
		{
			MessageDialog buttonState = (MessageDialog)s;
			SetButtonState(buttonState);
		}

		private static void SetButtonState(MessageDialog md)
		{
			if (md.PART_AffirmativeButton == null)
			{
				return;
			}
			switch (md.ButtonStyle)
			{
			case MessageDialogStyle.Affirmative:
				md.PART_AffirmativeButton.Visibility = Visibility.Visible;
				md.PART_NegativeButton.Visibility = Visibility.Collapsed;
				md.PART_FirstAuxiliaryButton.Visibility = Visibility.Collapsed;
				md.PART_SecondAuxiliaryButton.Visibility = Visibility.Collapsed;
				break;
			case MessageDialogStyle.AffirmativeAndNegative:
			case MessageDialogStyle.AffirmativeAndNegativeAndSingleAuxiliary:
			case MessageDialogStyle.AffirmativeAndNegativeAndDoubleAuxiliary:
				md.PART_AffirmativeButton.Visibility = Visibility.Visible;
				md.PART_NegativeButton.Visibility = Visibility.Visible;
				if (md.ButtonStyle == MessageDialogStyle.AffirmativeAndNegativeAndSingleAuxiliary || md.ButtonStyle == MessageDialogStyle.AffirmativeAndNegativeAndDoubleAuxiliary)
				{
					md.PART_FirstAuxiliaryButton.Visibility = Visibility.Visible;
				}
				if (md.ButtonStyle == MessageDialogStyle.AffirmativeAndNegativeAndDoubleAuxiliary)
				{
					md.PART_SecondAuxiliaryButton.Visibility = Visibility.Visible;
				}
				break;
			}
			md.AffirmativeButtonText = md.DialogSettings.AffirmativeButtonText;
			md.NegativeButtonText = md.DialogSettings.NegativeButtonText;
			md.FirstAuxiliaryButtonText = md.DialogSettings.FirstAuxiliaryButtonText;
			md.SecondAuxiliaryButtonText = md.DialogSettings.SecondAuxiliaryButtonText;
		}

		protected override void OnLoaded()
		{
			SetButtonState(this);
		}

		private void OnKeyCopyExecuted(object sender, ExecutedRoutedEventArgs e)
		{
			Clipboard.SetDataObject(Message);
		}

		private bool IsApplicable(MessageDialogResult value)
		{
			switch (value)
			{
			case MessageDialogResult.Affirmative:
				return PART_AffirmativeButton.IsVisible;
			case MessageDialogResult.Negative:
				return PART_NegativeButton.IsVisible;
			case MessageDialogResult.FirstAuxiliary:
				return PART_FirstAuxiliaryButton.IsVisible;
			case MessageDialogResult.SecondAuxiliary:
				return PART_SecondAuxiliaryButton.IsVisible;
			default:
				return false;
			}
		}
	}
}
