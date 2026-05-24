using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace WpfThemes.Controls
{
	public static class HintProxyFabric
	{
		private sealed class ComboBoxHintProxy : IHintProxy, IDisposable
		{
			private readonly ComboBox _comboBox;

			private readonly TextChangedEventHandler _comboBoxTextChangedEventHandler;

			public object Content
			{
				get
				{
					if (_comboBox.IsEditable)
					{
						return _comboBox.Text;
					}
					ComboBoxItem comboBoxItem = _comboBox.SelectedItem as ComboBoxItem;
					return (comboBoxItem != null) ? comboBoxItem.Content : _comboBox.SelectedItem;
				}
			}

			public bool IsLoaded
			{
				get
				{
					return _comboBox.IsLoaded;
				}
			}

			public bool IsVisible
			{
				get
				{
					return _comboBox.IsVisible;
				}
			}

			public event EventHandler ContentChanged;

			public event EventHandler IsVisibleChanged;

			public event EventHandler Loaded;

			public event EventHandler FocusedChanged;

			public ComboBoxHintProxy(ComboBox comboBox)
			{
				if (comboBox == null)
				{
					throw new ArgumentNullException("comboBox");
				}
				_comboBox = comboBox;
				_comboBoxTextChangedEventHandler = ComboBoxTextChanged;
				_comboBox.AddHandler(TextBoxBase.TextChangedEvent, _comboBoxTextChangedEventHandler);
				_comboBox.SelectionChanged += ComboBoxSelectionChanged;
				_comboBox.Loaded += ComboBoxLoaded;
				_comboBox.IsVisibleChanged += ComboBoxIsVisibleChanged;
				_comboBox.IsKeyboardFocusWithinChanged += ComboBoxIsKeyboardFocusWithinChanged;
			}

			public bool IsEmpty()
			{
				return string.IsNullOrEmpty(_comboBox.Text);
			}

			public bool IsFocused()
			{
				return _comboBox.IsEditable && _comboBox.IsKeyboardFocusWithin;
			}

			private void ComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
			{
				_comboBox.Dispatcher.InvokeAsync(delegate
				{
					EventHandler contentChanged = this.ContentChanged;
					if (contentChanged != null)
					{
						contentChanged(sender, EventArgs.Empty);
					}
				});
			}

			private void ComboBoxIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
			{
				EventHandler isVisibleChanged = this.IsVisibleChanged;
				if (isVisibleChanged != null)
				{
					isVisibleChanged(sender, EventArgs.Empty);
				}
			}

			private void ComboBoxLoaded(object sender, RoutedEventArgs e)
			{
				EventHandler loaded = this.Loaded;
				if (loaded != null)
				{
					loaded(sender, EventArgs.Empty);
				}
			}

			private void ComboBoxTextChanged(object sender, TextChangedEventArgs e)
			{
				EventHandler contentChanged = this.ContentChanged;
				if (contentChanged != null)
				{
					contentChanged(sender, EventArgs.Empty);
				}
			}

			private void ComboBoxIsKeyboardFocusWithinChanged(object sender, DependencyPropertyChangedEventArgs e)
			{
				EventHandler focusedChanged = this.FocusedChanged;
				if (focusedChanged != null)
				{
					focusedChanged(sender, EventArgs.Empty);
				}
			}

			public void Dispose()
			{
				_comboBox.RemoveHandler(TextBoxBase.TextChangedEvent, _comboBoxTextChangedEventHandler);
				_comboBox.Loaded -= ComboBoxLoaded;
				_comboBox.IsVisibleChanged -= ComboBoxIsVisibleChanged;
				_comboBox.SelectionChanged -= ComboBoxSelectionChanged;
				_comboBox.IsKeyboardFocusWithinChanged -= ComboBoxIsKeyboardFocusWithinChanged;
			}
		}

		private sealed class HintProxyBuilder
		{
			private readonly Func<Control, bool> _canBuild;

			private readonly Func<Control, IHintProxy> _build;

			public HintProxyBuilder(Func<Control, bool> canBuild, Func<Control, IHintProxy> build)
			{
				if (canBuild == null)
				{
					throw new ArgumentNullException("canBuild");
				}
				if (build == null)
				{
					throw new ArgumentNullException("build");
				}
				_canBuild = canBuild;
				_build = build;
			}

			public bool CanBuild(Control control)
			{
				return _canBuild(control);
			}

			public IHintProxy Build(Control control)
			{
				return _build(control);
			}
		}

		private sealed class PasswordBoxHintProxy : IHintProxy, IDisposable
		{
			private readonly PasswordBox _passwordBox;

			public object Content
			{
				get
				{
					return _passwordBox.Password;
				}
			}

			public bool IsLoaded
			{
				get
				{
					return _passwordBox.IsLoaded;
				}
			}

			public bool IsVisible
			{
				get
				{
					return _passwordBox.IsVisible;
				}
			}

			public event EventHandler ContentChanged;

			public event EventHandler IsVisibleChanged;

			public event EventHandler Loaded;

			public event EventHandler FocusedChanged;

			public bool IsEmpty()
			{
				return string.IsNullOrEmpty(_passwordBox.Password);
			}

			public bool IsFocused()
			{
				return _passwordBox.IsKeyboardFocused;
			}

			public PasswordBoxHintProxy(PasswordBox passwordBox)
			{
				if (passwordBox == null)
				{
					throw new ArgumentNullException("passwordBox");
				}
				_passwordBox = passwordBox;
				_passwordBox.PasswordChanged += PasswordBoxPasswordChanged;
				_passwordBox.Loaded += PasswordBoxLoaded;
				_passwordBox.IsVisibleChanged += PasswordBoxIsVisibleChanged;
				_passwordBox.IsKeyboardFocusedChanged += PasswordBoxIsKeyboardFocusedChanged;
			}

			private void PasswordBoxIsKeyboardFocusedChanged(object sender, DependencyPropertyChangedEventArgs e)
			{
				EventHandler focusedChanged = this.FocusedChanged;
				if (focusedChanged != null)
				{
					focusedChanged(this, EventArgs.Empty);
				}
			}

			private void PasswordBoxIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
			{
				EventHandler isVisibleChanged = this.IsVisibleChanged;
				if (isVisibleChanged != null)
				{
					isVisibleChanged(this, EventArgs.Empty);
				}
			}

			private void PasswordBoxLoaded(object sender, RoutedEventArgs e)
			{
				EventHandler loaded = this.Loaded;
				if (loaded != null)
				{
					loaded(this, EventArgs.Empty);
				}
			}

			private void PasswordBoxPasswordChanged(object sender, RoutedEventArgs e)
			{
				EventHandler contentChanged = this.ContentChanged;
				if (contentChanged != null)
				{
					contentChanged(this, EventArgs.Empty);
				}
			}

			public void Dispose()
			{
				_passwordBox.PasswordChanged -= PasswordBoxPasswordChanged;
				_passwordBox.Loaded -= PasswordBoxLoaded;
				_passwordBox.IsVisibleChanged -= PasswordBoxIsVisibleChanged;
				_passwordBox.IsKeyboardFocusedChanged -= PasswordBoxIsKeyboardFocusedChanged;
			}
		}

		private sealed class TextBoxHintProxy : IHintProxy, IDisposable
		{
			private readonly TextBox _textBox;

			public object Content
			{
				get
				{
					return _textBox.Text;
				}
			}

			public bool IsLoaded
			{
				get
				{
					return _textBox.IsLoaded;
				}
			}

			public bool IsVisible
			{
				get
				{
					return _textBox.IsVisible;
				}
			}

			public event EventHandler ContentChanged;

			public event EventHandler IsVisibleChanged;

			public event EventHandler Loaded;

			public event EventHandler FocusedChanged;

			public bool IsEmpty()
			{
				return string.IsNullOrEmpty(_textBox.Text);
			}

			public bool IsFocused()
			{
				return _textBox.IsKeyboardFocused;
			}

			public TextBoxHintProxy(TextBox textBox)
			{
				if (textBox == null)
				{
					throw new ArgumentNullException("textBox");
				}
				_textBox = textBox;
				_textBox.TextChanged += TextBoxTextChanged;
				_textBox.Loaded += TextBoxLoaded;
				_textBox.IsVisibleChanged += TextBoxIsVisibleChanged;
				_textBox.IsKeyboardFocusedChanged += TextBoxIsKeyboardFocusedChanged;
			}

			private void TextBoxIsKeyboardFocusedChanged(object sender, DependencyPropertyChangedEventArgs e)
			{
				EventHandler focusedChanged = this.FocusedChanged;
				if (focusedChanged != null)
				{
					focusedChanged(sender, EventArgs.Empty);
				}
			}

			private void TextBoxIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
			{
				EventHandler isVisibleChanged = this.IsVisibleChanged;
				if (isVisibleChanged != null)
				{
					isVisibleChanged(sender, EventArgs.Empty);
				}
			}

			private void TextBoxLoaded(object sender, RoutedEventArgs e)
			{
				EventHandler loaded = this.Loaded;
				if (loaded != null)
				{
					loaded(sender, EventArgs.Empty);
				}
			}

			private void TextBoxTextChanged(object sender, TextChangedEventArgs e)
			{
				EventHandler contentChanged = this.ContentChanged;
				if (contentChanged != null)
				{
					contentChanged(sender, EventArgs.Empty);
				}
			}

			public void Dispose()
			{
				_textBox.TextChanged -= TextBoxTextChanged;
				_textBox.Loaded -= TextBoxLoaded;
				_textBox.IsVisibleChanged -= TextBoxIsVisibleChanged;
				_textBox.IsKeyboardFocusedChanged -= TextBoxIsKeyboardFocusedChanged;
			}
		}

		private static readonly List<HintProxyBuilder> Builders;

		static HintProxyFabric()
		{
			Builders = new List<HintProxyBuilder>();
			Builders.Add(new HintProxyBuilder((Control c) => c is ComboBox, (Control c) => new ComboBoxHintProxy((ComboBox)c)));
			Builders.Add(new HintProxyBuilder((Control c) => c is TextBox, (Control c) => new TextBoxHintProxy((TextBox)c)));
			Builders.Add(new HintProxyBuilder((Control c) => c is PasswordBox, (Control c) => new PasswordBoxHintProxy((PasswordBox)c)));
		}

		public static void RegisterBuilder(Func<Control, bool> canBuild, Func<Control, IHintProxy> build)
		{
			Builders.Add(new HintProxyBuilder(canBuild, build));
		}

		public static IHintProxy Get(Control control)
		{
			HintProxyBuilder hintProxyBuilder = Builders.FirstOrDefault((HintProxyBuilder v) => v.CanBuild(control));
			if (hintProxyBuilder == null)
			{
				throw new NotImplementedException();
			}
			return hintProxyBuilder.Build(control);
		}
	}
}
