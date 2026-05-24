using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace WpfThemes.Controls.Dialogs
{
	public abstract class BaseDialog : ContentControl
	{
		public static readonly DependencyProperty TitleProperty;

		public static readonly DependencyProperty DialogTopProperty;

		public static readonly DependencyProperty DialogBottomProperty;

		public static readonly DependencyProperty DialogTitleFontSizeProperty;

		public static readonly DependencyProperty DialogMessageFontSizeProperty;

		public MetroDialogSettings DialogSettings { get; private set; }

		public string Title
		{
			get
			{
				return (string)GetValue(TitleProperty);
			}
			set
			{
				SetValue(TitleProperty, value);
			}
		}

		public object DialogTop
		{
			get
			{
				return GetValue(DialogTopProperty);
			}
			set
			{
				SetValue(DialogTopProperty, value);
			}
		}

		public object DialogBottom
		{
			get
			{
				return GetValue(DialogBottomProperty);
			}
			set
			{
				SetValue(DialogBottomProperty, value);
			}
		}

		public double DialogTitleFontSize
		{
			get
			{
				return (double)GetValue(DialogTitleFontSizeProperty);
			}
			set
			{
				SetValue(DialogTitleFontSizeProperty, value);
			}
		}

		public double DialogMessageFontSize
		{
			get
			{
				return (double)GetValue(DialogMessageFontSizeProperty);
			}
			set
			{
				SetValue(DialogMessageFontSizeProperty, value);
			}
		}

		internal SizeChangedEventHandler SizeChangedHandler { get; set; }

		protected internal Window ParentDialogWindow { get; internal set; }

		protected internal ThemedWindow OwningWindow { get; internal set; }

		static BaseDialog()
		{
			TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(BaseDialog), new PropertyMetadata((object)null));
			DialogTopProperty = DependencyProperty.Register("DialogTop", typeof(object), typeof(BaseDialog), new PropertyMetadata(null));
			DialogBottomProperty = DependencyProperty.Register("DialogBottom", typeof(object), typeof(BaseDialog), new PropertyMetadata(null));
			DialogTitleFontSizeProperty = DependencyProperty.Register("DialogTitleFontSize", typeof(double), typeof(BaseDialog), new PropertyMetadata(26.0));
			DialogMessageFontSizeProperty = DependencyProperty.Register("DialogMessageFontSize", typeof(double), typeof(BaseDialog), new PropertyMetadata(15.0));
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(BaseDialog), new FrameworkPropertyMetadata(typeof(BaseDialog)));
		}

		protected BaseDialog(ThemedWindow owningWindow, MetroDialogSettings settings)
		{
			Initialize(owningWindow, settings);
		}

		protected BaseDialog()
			: this(null, new MetroDialogSettings())
		{
		}

		protected virtual MetroDialogSettings ConfigureSettings(MetroDialogSettings settings)
		{
			return settings;
		}

		private void Initialize(ThemedWindow owningWindow, MetroDialogSettings settings)
		{
			OwningWindow = owningWindow;
			DialogSettings = ConfigureSettings(settings ?? ((owningWindow != null) ? owningWindow.MetroDialogOptions : null) ?? new MetroDialogSettings());
			base.Loaded += BaseMetroDialogLoaded;
		}

		private void BaseMetroDialogLoaded(object sender, RoutedEventArgs e)
		{
			OnLoaded();
		}

		protected virtual void OnLoaded()
		{
		}

		public Task WaitForLoadAsync()
		{
			base.Dispatcher.VerifyAccess();
			if (base.IsLoaded)
			{
				return new Task(delegate
				{
				});
			}
			if (!DialogSettings.AnimateShow)
			{
				base.Opacity = 1.0;
			}
			TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
			RoutedEventHandler handler = null;
			handler = delegate
			{
				base.Loaded -= handler;
				Focus();
				tcs.TrySetResult(null);
			};
			base.Loaded += handler;
			return tcs.Task;
		}

		public Task RequestCloseAsync()
		{
			if (OnRequestClose())
			{
				if (ParentDialogWindow == null)
				{
					return OwningWindow.HideMetroDialogAsync(this);
				}
				return _WaitForCloseAsync().ContinueWith(delegate
				{
					ParentDialogWindow.Dispatcher.Invoke(delegate
					{
						ParentDialogWindow.Close();
					});
				});
			}
			return Task.Factory.StartNew(delegate
			{
			});
		}

		protected internal virtual void OnShown()
		{
		}

		protected internal virtual void OnClose()
		{
			Window parentDialogWindow = ParentDialogWindow;
			if (parentDialogWindow != null)
			{
				parentDialogWindow.Close();
			}
		}

		protected internal virtual bool OnRequestClose()
		{
			return true;
		}

		public Task WaitUntilUnloadedAsync()
		{
			TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
			base.Unloaded += delegate
			{
				tcs.TrySetResult(null);
			};
			return tcs.Task;
		}

		public Task _WaitForCloseAsync()
		{
			TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
			if (DialogSettings.AnimateHide)
			{
				Storyboard closingStoryboard = TryFindResource("DialogCloseStoryboard") as Storyboard;
				if (closingStoryboard == null)
				{
					throw new InvalidOperationException("Unable to find the dialog closing storyboard. Did you forget to add BaseDialog.xaml to your merged dictionaries?");
				}
				EventHandler handler = null;
				handler = delegate
				{
					closingStoryboard.Completed -= handler;
					tcs.TrySetResult(null);
				};
				closingStoryboard = closingStoryboard.Clone();
				closingStoryboard.Completed += handler;
				closingStoryboard.Begin(this);
			}
			else
			{
				base.Opacity = 0.0;
				tcs.TrySetResult(null);
			}
			return tcs.Task;
		}

		protected override AutomationPeer OnCreateAutomationPeer()
		{
			return new MetroDialogAutomationPeer(this);
		}
	}
}
