using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;

namespace WpfThemes.Controls.Dialogs
{
	public partial class InputDialog : BaseDialog
	{
		public static readonly DependencyProperty MessageProperty = DependencyProperty.Register("Message", typeof(string), typeof(InputDialog), new PropertyMetadata((object)null));

		public static readonly DependencyProperty InputProperty = DependencyProperty.Register("Input", typeof(string), typeof(InputDialog), new PropertyMetadata((object)null));

		public static readonly DependencyProperty AffirmativeButtonTextProperty = DependencyProperty.Register("AffirmativeButtonText", typeof(string), typeof(InputDialog), new PropertyMetadata("OK"));

		public static readonly DependencyProperty NegativeButtonTextProperty = DependencyProperty.Register("NegativeButtonText", typeof(string), typeof(InputDialog), new PropertyMetadata("Cancel"));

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

		public string Input
		{
			get
			{
				return (string)GetValue(InputProperty);
			}
			set
			{
				SetValue(InputProperty, value);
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

		internal InputDialog()
			: this(null)
		{
		}

		internal InputDialog(ThemedWindow parentWindow)
			: this(parentWindow, null)
		{
		}

		internal InputDialog(ThemedWindow parentWindow, MetroDialogSettings settings)
			: base(parentWindow, settings)
		{
			InitializeComponent();
		}

		internal void SetValidationRule(ValidationRule validationRule)
		{
			Binding binding = BindingOperations.GetBinding(PART_TextBox, TextBox.TextProperty);
			if (binding != null)
			{
				binding.ValidationRules.Clear();
				validationRule.ValidatesOnTargetUpdated = true;
				binding.ValidationRules.Add(validationRule);
			}
		}

		internal Task<string> WaitForButtonPressAsync()
		{
			base.Dispatcher.BeginInvoke((Action)delegate
			{
				Focus();
				PART_TextBox.Focus();
			});
			TaskCompletionSource<string> tcs = new TaskCompletionSource<string>();
			RoutedEventHandler negativeHandler = null;
			KeyEventHandler negativeKeyHandler = null;
			RoutedEventHandler affirmativeHandler = null;
			KeyEventHandler affirmativeKeyHandler = null;
			KeyEventHandler escapeKeyHandler = null;
			Action cleanUpHandlers = null;
			CancellationTokenRegistration cancellationTokenRegistration = base.DialogSettings.CancellationToken.Register(delegate
			{
				cleanUpHandlers();
				tcs.TrySetResult(null);
			});
			cleanUpHandlers = delegate
			{
				PART_TextBox.KeyDown -= affirmativeKeyHandler;
				base.KeyDown -= escapeKeyHandler;
				PART_NegativeButton.Click -= negativeHandler;
				PART_AffirmativeButton.Click -= affirmativeHandler;
				PART_NegativeButton.KeyDown -= negativeKeyHandler;
				PART_AffirmativeButton.KeyDown -= affirmativeKeyHandler;
				cancellationTokenRegistration.Dispose();
			};
			escapeKeyHandler = delegate(object _, KeyEventArgs e)
			{
				if (e.Key == Key.Escape)
				{
					cleanUpHandlers();
					tcs.TrySetResult(null);
				}
			};
			negativeKeyHandler = delegate(object _, KeyEventArgs e)
			{
				if (e.Key == Key.Return)
				{
					cleanUpHandlers();
					tcs.TrySetResult(null);
				}
			};
			affirmativeKeyHandler = delegate(object _, KeyEventArgs e)
			{
				if (e.Key == Key.Return)
				{
					cleanUpHandlers();
					tcs.TrySetResult(Input);
				}
			};
			negativeHandler = delegate(object _, RoutedEventArgs e)
			{
				cleanUpHandlers();
				tcs.TrySetResult(null);
				e.Handled = true;
			};
			affirmativeHandler = delegate(object _, RoutedEventArgs e)
			{
				cleanUpHandlers();
				tcs.TrySetResult(Input);
				e.Handled = true;
			};
			PART_NegativeButton.KeyDown += negativeKeyHandler;
			PART_AffirmativeButton.KeyDown += affirmativeKeyHandler;
			PART_TextBox.KeyDown += affirmativeKeyHandler;
			base.KeyDown += escapeKeyHandler;
			PART_NegativeButton.Click += negativeHandler;
			PART_AffirmativeButton.Click += affirmativeHandler;
			return tcs.Task;
		}

		protected override void OnLoaded()
		{
			AffirmativeButtonText = base.DialogSettings.AffirmativeButtonText;
			NegativeButtonText = base.DialogSettings.NegativeButtonText;
		}

	}
}
