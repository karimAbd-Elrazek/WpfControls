using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Media;

namespace WpfThemes.Controls
{
	public class FormsTextBox : System.Windows.Controls.TextBox
	{
		private System.Windows.Controls.TextBox _textBox;

		private System.Windows.Forms.TextBox _formsTextBox;

		private bool _stopLayoutUpdatedEvent;

		public new static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(FormsTextBox), new PropertyMetadata((object)null));

		public static readonly DependencyProperty ProhibitedSymbolsProperty = DependencyProperty.Register("ProhibitedSymbols", typeof(ICollection<string>), typeof(FormsTextBox), new PropertyMetadata((object)null));

		private ThemedWindow _window;

		private TextBoxOverlayWF _textBoxOverlayWf;

		public new string Text
		{
			get
			{
				return (string)GetValue(TextProperty);
			}
			set
			{
				SetValue(TextProperty, value);
			}
		}

		public ICollection<string> ProhibitedSymbols
		{
			get
			{
				return (ICollection<string>)GetValue(ProhibitedSymbolsProperty);
			}
			set
			{
				SetValue(ProhibitedSymbolsProperty, value);
			}
		}

		public override void OnApplyTemplate()
		{
			base.OnApplyTemplate();
			_textBox = (System.Windows.Controls.TextBox)GetTemplateChild("PART_TextBox");
			Text = RemoveProhibitedSymbols(Text);
			_textBox.SetBinding(System.Windows.Controls.TextBox.TextProperty, new System.Windows.Data.Binding("Text")
			{
				Source = this,
				Mode = BindingMode.TwoWay,
				UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
			});
		}

		private void FormsTextBoxOnPreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
		{
			if (e.KeyCode == Keys.Delete && !string.IsNullOrEmpty(_formsTextBox.SelectedText))
			{
				int selectionStart = _formsTextBox.SelectionStart;
				_formsTextBox.Text = _formsTextBox.Text.Remove(selectionStart, _formsTextBox.SelectionLength);
				_formsTextBox.SelectionStart = selectionStart;
				_formsTextBox.SelectionLength = 0;
			}
		}

		protected override void OnRender(DrawingContext drawingContext)
		{
			base.OnRender(drawingContext);
			Border formsTextBoxBorder = (Border)GetTemplateChild("PART_FormsTextBoxBorder");
			_textBoxOverlayWf = new TextBoxOverlayWF(formsTextBoxBorder);
			_textBoxOverlayWf.SetBackground(WpfBrushToDrawingColor((SolidColorBrush)FindResource("WhiteBrush")));
			_formsTextBox = _textBoxOverlayWf.TextBox;
			_formsTextBox.BorderStyle = BorderStyle.None;
			_formsTextBox.Multiline = false;
			_formsTextBox.ForeColor = WpfBrushToDrawingColor((SolidColorBrush)FindResource("BlackBrush"));
			_formsTextBox.Text = Text;
			_formsTextBox.TextChanged += FormsTextBoxOnTextChanged;
			_textBox.TextChanged += TextBoxOnTextChanged;
			_formsTextBox.PreviewKeyDown += FormsTextBoxOnPreviewKeyDown;
			_textBox.GotFocus += delegate
			{
				_formsTextBox.Focus();
			};
			_window = (ThemedWindow)Window.GetWindow(this);
			ThemeManager.IsThemeChanged += delegate
			{
				_formsTextBox.ForeColor = WpfBrushToDrawingColor((SolidColorBrush)FindResource("BlackBrush"));
				_textBox.Foreground = _textBox.Background;
				_textBoxOverlayWf.SetBackground(WpfBrushToDrawingColor((SolidColorBrush)FindResource("WhiteBrush")));
				_formsTextBox.BackColor = WpfBrushToDrawingColor((SolidColorBrush)FindResource("WhiteBrush"));
			};
			FrameworkElement container = _window;
			ScrollViewer scrollViewer = FindAncestor<ScrollViewer>(formsTextBoxBorder);
			if (scrollViewer != null)
			{
				container = scrollViewer;
			}
			formsTextBoxBorder.LayoutUpdated += delegate
			{
				if (!_stopLayoutUpdatedEvent)
				{
					bool flag = IsUserVisible(formsTextBoxBorder, container);
					_textBoxOverlayWf.SetOpacity(flag ? 1 : 0);
				}
			};
			object value = _textBox.GetValue(TextFieldAssist.DecorationVisibilityProperty);
			if (value is Visibility && (Visibility)value == Visibility.Visible)
			{
				Underline underline = (Underline)_textBox.Template.FindName("Underline", _textBox);
				CornerRadius cornerRadius = (CornerRadius)_textBox.GetValue(ControlsAssist.CornerRadiusProperty);
				underline.Margin = new Thickness(cornerRadius.BottomLeft, 0.0, cornerRadius.BottomRight, 0.0);
				_formsTextBox.GotFocus += delegate
				{
					underline.IsActive = true;
				};
				_formsTextBox.LostFocus += delegate
				{
					underline.IsActive = false;
				};
			}
			System.Windows.Controls.Button clearButton = null;
			System.Windows.Media.Brush clearButtonForeground = (SolidColorBrush)FindResource("BlackBrush");
			value = _textBox.GetValue(TextFieldAssist.ClearTextButtonProperty);
			if (value is bool && (bool)value)
			{
				clearButton = (System.Windows.Controls.Button)_textBox.Template.FindName("clearButton", _textBox);
				clearButtonForeground = clearButton.Foreground;
			}
			_formsTextBox.MouseEnter += delegate
			{
				_textBox.BorderBrush = (SolidColorBrush)FindResource("AccentColorBrush");
				if (clearButton != null)
				{
					clearButton.Foreground = (SolidColorBrush)FindResource("AccentColorBrush");
				}
			};
			_formsTextBox.MouseLeave += delegate
			{
				_textBox.BorderBrush = (SolidColorBrush)FindResource("BoxesBorderBrush");
				if (clearButton != null)
				{
					clearButton.Foreground = clearButtonForeground;
				}
			};
			SolidColorBrush br = (SolidColorBrush)FindResource("BlackBrush");
			_formsTextBox.ForeColor = WpfBrushToDrawingColor(br);
			_textBox.Foreground = _textBox.Background;
			_formsTextBox.BackColor = WpfBrushToDrawingColor((SolidColorBrush)FindResource("WhiteBrush"));
			if (base.IsEnabled)
			{
				MakeFormVisible();
			}
			else
			{
				MakeFormInvisible();
			}
			_window.OverlayVisibilityChanged += async delegate
			{
				await Task.Delay(200);
				if (base.IsEnabled)
				{
					if (_window.IsOverlayVisible())
					{
						MakeFormInvisible();
					}
					else
					{
						MakeFormVisible();
					}
				}
			};
			_window.FlyoutsStatusChanged += delegate(object _, RoutedEventArgs args)
			{
				if (base.IsEnabled)
				{
					if (((ThemedWindow.FlyoutStatusChangedRoutedEventArgs)args).ChangedFlyout.IsOpen)
					{
						MakeFormInvisible();
					}
					else
					{
						MakeFormVisible();
					}
				}
			};
		}

		protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
		{
			base.OnPropertyChanged(e);
			if (e.Property.Name == "IsEnabled" && _textBoxOverlayWf != null)
			{
				if (base.IsEnabled)
				{
					MakeFormVisible();
				}
				else
				{
					MakeFormInvisible();
				}
			}
		}

		private void MakeFormVisible()
		{
			_stopLayoutUpdatedEvent = false;
			_textBoxOverlayWf.SetOpacity(1.0);
			_textBox.Foreground = _textBox.Background;
		}

		private void MakeFormInvisible()
		{
			_stopLayoutUpdatedEvent = true;
			_textBoxOverlayWf.SetOpacity(0.0);
			_textBox.Foreground = (SolidColorBrush)FindResource("BlackBrush");
		}

		private void FormsTextBoxOnTextChanged(object sender, EventArgs e)
		{
			_textBox.TextChanged -= TextBoxOnTextChanged;
			string text = RemoveProhibitedSymbols(_formsTextBox.Text);
			_textBox.Text = text;
			_textBox.TextChanged += TextBoxOnTextChanged;
			_formsTextBox.TextChanged -= FormsTextBoxOnTextChanged;
			_formsTextBox.Text = text;
			_formsTextBox.TextChanged += FormsTextBoxOnTextChanged;
		}

		private void TextBoxOnTextChanged(object sender, TextChangedEventArgs e)
		{
			_formsTextBox.TextChanged -= FormsTextBoxOnTextChanged;
			string text = RemoveProhibitedSymbols(_textBox.Text);
			_formsTextBox.Text = text;
			_formsTextBox.TextChanged += FormsTextBoxOnTextChanged;
			_textBox.TextChanged -= TextBoxOnTextChanged;
			_textBox.Text = text;
			_textBox.TextChanged += TextBoxOnTextChanged;
		}

		private System.Drawing.Color WpfBrushToDrawingColor(SolidColorBrush br)
		{
			return System.Drawing.Color.FromArgb(br.Color.A, br.Color.R, br.Color.G, br.Color.B);
		}

		private string RemoveProhibitedSymbols(string text)
		{
			if (ProhibitedSymbols == null || ProhibitedSymbols.Count == 0)
			{
				return text;
			}
			foreach (string prohibitedSymbol in ProhibitedSymbols)
			{
				text = text.Replace(prohibitedSymbol, string.Empty);
			}
			return text;
		}

		private bool IsUserVisible(FrameworkElement element, FrameworkElement container)
		{
			if (element == null || container == null)
			{
				return false;
			}
			if (!element.IsVisible)
			{
				return false;
			}
			Rect rect = element.TransformToAncestor(container).TransformBounds(new Rect(0.0, 0.0, element.ActualWidth, element.ActualHeight));
			Rect rect2 = new Rect(0.0, 0.0, container.ActualWidth, container.ActualHeight);
			return rect2.Contains(rect.TopLeft) || rect2.Contains(rect.BottomRight);
		}

		private static T FindAncestor<T>(DependencyObject child) where T : DependencyObject
		{
			for (DependencyObject parent = VisualTreeHelper.GetParent(child); parent != null; parent = VisualTreeHelper.GetParent(parent))
			{
				T val = parent as T;
				if (val != null)
				{
					return val;
				}
			}
			return null;
		}
	}
}
