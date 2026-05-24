using System;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using ControlzEx.Native;
using ControlzEx.Windows.Shell;

namespace WpfThemes.Controls
{
	[TemplatePart(Name = "PART_Min", Type = typeof(Button))]
	[TemplatePart(Name = "PART_Max", Type = typeof(Button))]
	[TemplatePart(Name = "PART_Close", Type = typeof(Button))]
	public class WindowButtonCommands : ContentControl, INotifyPropertyChanged
	{
		public delegate void ClosingWindowEventHandler(object sender, ClosingWindowEventHandlerArgs args);

		public static readonly DependencyProperty MinimizeProperty;

		public static readonly DependencyProperty MaximizeProperty;

		public static readonly DependencyProperty CloseProperty;

		public static readonly DependencyProperty RestoreProperty;

		private Button min;

		private Button max;

		private Button close;

		private SafeLibraryHandle user32;

		private ThemedWindow _parentWindow;

		public string Minimize
		{
			get
			{
				return (string)GetValue(MinimizeProperty);
			}
			set
			{
				SetValue(MinimizeProperty, value);
			}
		}

		public string Maximize
		{
			get
			{
				return (string)GetValue(MaximizeProperty);
			}
			set
			{
				SetValue(MaximizeProperty, value);
			}
		}

		public string Close
		{
			get
			{
				return (string)GetValue(CloseProperty);
			}
			set
			{
				SetValue(CloseProperty, value);
			}
		}

		public string Restore
		{
			get
			{
				return (string)GetValue(RestoreProperty);
			}
			set
			{
				SetValue(RestoreProperty, value);
			}
		}

		public ThemedWindow ParentWindow
		{
			get
			{
				return _parentWindow;
			}
			set
			{
				if (!object.Equals(_parentWindow, value))
				{
					_parentWindow = value;
					RaisePropertyChanged("ParentWindow");
				}
			}
		}

		public event ClosingWindowEventHandler ClosingWindow;

		public event PropertyChangedEventHandler PropertyChanged;

		static WindowButtonCommands()
		{
			MinimizeProperty = DependencyProperty.Register("Minimize", typeof(string), typeof(WindowButtonCommands), new PropertyMetadata(null));
			MaximizeProperty = DependencyProperty.Register("Maximize", typeof(string), typeof(WindowButtonCommands), new PropertyMetadata(null));
			CloseProperty = DependencyProperty.Register("Close", typeof(string), typeof(WindowButtonCommands), new PropertyMetadata(null));
			RestoreProperty = DependencyProperty.Register("Restore", typeof(string), typeof(WindowButtonCommands), new PropertyMetadata(null));
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(WindowButtonCommands), new FrameworkPropertyMetadata(typeof(WindowButtonCommands)));
		}

		public WindowButtonCommands()
		{
			base.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
			{
				if (string.IsNullOrWhiteSpace(Minimize))
				{
					SetCurrentValue(MinimizeProperty, GetCaption(900));
				}
				if (string.IsNullOrWhiteSpace(Maximize))
				{
					SetCurrentValue(MaximizeProperty, GetCaption(901));
				}
				if (string.IsNullOrWhiteSpace(Close))
				{
					SetCurrentValue(CloseProperty, GetCaption(905));
				}
				if (string.IsNullOrWhiteSpace(Restore))
				{
					SetCurrentValue(RestoreProperty, GetCaption(903));
				}
			});
		}

		private string GetCaption(int id)
		{
			if (user32 == null)
			{
				user32 = UnsafeNativeMethods.LoadLibrary(Environment.SystemDirectory + "\\User32.dll");
			}
			StringBuilder stringBuilder = new StringBuilder(256);
			UnsafeNativeMethods.LoadString(user32, (uint)id, stringBuilder, stringBuilder.Capacity);
			return stringBuilder.ToString().Replace("&", "");
		}

		public override void OnApplyTemplate()
		{
			base.OnApplyTemplate();
			close = base.Template.FindName("PART_Close", this) as Button;
			if (close != null)
			{
				close.Click += CloseClick;
			}
			max = base.Template.FindName("PART_Max", this) as Button;
			if (max != null)
			{
				max.Click += MaximizeClick;
			}
			min = base.Template.FindName("PART_Min", this) as Button;
			if (min != null)
			{
				min.Click += MinimizeClick;
			}
		}

		protected void OnClosingWindow(ClosingWindowEventHandlerArgs args)
		{
			ClosingWindowEventHandler closingWindow = this.ClosingWindow;
			if (closingWindow != null)
			{
				closingWindow(this, args);
			}
		}

		private void MinimizeClick(object sender, RoutedEventArgs e)
		{
			if (ParentWindow != null)
			{
				ControlzEx.Windows.Shell.SystemCommands.MinimizeWindow(ParentWindow);
			}
		}

		private void MaximizeClick(object sender, RoutedEventArgs e)
		{
			if (ParentWindow != null)
			{
				if (ParentWindow.WindowState == WindowState.Maximized)
				{
					ControlzEx.Windows.Shell.SystemCommands.RestoreWindow(ParentWindow);
				}
				else
				{
					ControlzEx.Windows.Shell.SystemCommands.MaximizeWindow(ParentWindow);
				}
			}
		}

		private void CloseClick(object sender, RoutedEventArgs e)
		{
			ClosingWindowEventHandlerArgs closingWindowEventHandlerArgs = new ClosingWindowEventHandlerArgs();
			OnClosingWindow(closingWindowEventHandlerArgs);
			if (!closingWindowEventHandlerArgs.Cancelled && ParentWindow != null)
			{
				ParentWindow.Close();
			}
		}

		protected virtual void RaisePropertyChanged(string propertyName = null)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}
	}
}
