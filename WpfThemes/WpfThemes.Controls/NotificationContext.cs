using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using WpfThemes.Transitions;

namespace WpfThemes.Controls
{
	public class NotificationContext : INotifyPropertyChanged
	{
		private readonly ThemedWindow _window;

		private bool _isOpen;

		private HorizontalAlignment _horizontalAlignment;

		private VerticalAlignment _verticalAlignment;

		private string _text;

		private double _windowWidthFraction = 0.333;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly TranslateParams _003CTranslateParams_003Ek__BackingField;

		public HorizontalAlignment HorizontalAlignment
		{
			get
			{
				return _horizontalAlignment;
			}
			set
			{
				if (_horizontalAlignment != value)
				{
					_horizontalAlignment = value;
					OnPropertyChanged("HorizontalAlignment");
				}
			}
		}

		public VerticalAlignment VerticalAlignment
		{
			get
			{
				return _verticalAlignment;
			}
			set
			{
				if (value != _verticalAlignment)
				{
					_verticalAlignment = value;
					OnPropertyChanged("VerticalAlignment");
				}
			}
		}

		public double WindowWidthFraction
		{
			get
			{
				return _windowWidthFraction;
			}
			set
			{
				if (!value.Equals(_windowWidthFraction))
				{
					_windowWidthFraction = value;
					OnPropertyChanged("WindowWidthFraction");
					SetMaxWidth();
				}
			}
		}

		public double MaxWidth { get; private set; }

		public string Text
		{
			get
			{
				return _text;
			}
			set
			{
				if (!(value == _text))
				{
					_text = value;
					OnPropertyChanged("Text");
				}
			}
		}

		public bool IsOpen
		{
			get
			{
				return _isOpen;
			}
			set
			{
				if (_isOpen != value)
				{
					_isOpen = value;
					OnPropertyChanged("IsOpen");
				}
			}
		}

		public TranslateParams TranslateParams
		{
			[CompilerGenerated]
			get
			{
				return _003CTranslateParams_003Ek__BackingField;
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		public NotificationContext(ThemedWindow window)
		{
			_window = window;
			window.SizeChanged += WindowOnSizeChanged;
			_003CTranslateParams_003Ek__BackingField = new TranslateParams
			{
				From = new Point(0.0, -20.0),
				To = new Point(0.0, 0.0),
				Duration = 200.0,
				TransitionOn = TransitionOn.Visibility
			};
		}

		private void WindowOnSizeChanged(object sender, SizeChangedEventArgs e)
		{
			SetMaxWidth();
		}

		private void SetMaxWidth()
		{
			MaxWidth = _window.ActualWidth * WindowWidthFraction;
			OnPropertyChanged("MaxWidth");
		}

		protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}
	}
}
