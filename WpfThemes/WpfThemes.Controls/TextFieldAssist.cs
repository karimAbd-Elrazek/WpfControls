using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;

namespace WpfThemes.Controls
{
	public static class TextFieldAssist
	{
		public static readonly DependencyProperty TextBoxViewMarginProperty = DependencyProperty.RegisterAttached("TextBoxViewMargin", typeof(Thickness), typeof(TextFieldAssist), new FrameworkPropertyMetadata(new Thickness(double.NegativeInfinity), FrameworkPropertyMetadataOptions.Inherits, TextBoxViewMarginPropertyChangedCallback));

		public static readonly DependencyProperty DecorationVisibilityProperty = DependencyProperty.RegisterAttached("DecorationVisibility", typeof(Visibility), typeof(TextFieldAssist), new PropertyMetadata(Visibility.Visible));

		public static readonly DependencyProperty ClearTextButtonProperty = DependencyProperty.RegisterAttached("ClearTextButton", typeof(bool), typeof(TextFieldAssist), new FrameworkPropertyMetadata(false, ButtonCommandOrClearTextChanged));

		public static readonly DependencyProperty HasTextProperty = DependencyProperty.RegisterAttached("HasText", typeof(bool), typeof(TextFieldAssist), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender));

		public static readonly DependencyProperty TextLengthProperty = DependencyProperty.RegisterAttached("TextLength", typeof(int), typeof(TextFieldAssist), new UIPropertyMetadata(0));

		public static readonly DependencyProperty IsClearTextButtonBehaviorEnabledProperty = DependencyProperty.RegisterAttached("IsClearTextButtonBehaviorEnabled", typeof(bool), typeof(TextFieldAssist), new FrameworkPropertyMetadata(false, IsClearTextButtonBehaviorEnabledChanged));

		public static readonly DependencyProperty ButtonCommandProperty = DependencyProperty.RegisterAttached("ButtonCommand", typeof(ICommand), typeof(TextFieldAssist), new FrameworkPropertyMetadata(null, ButtonCommandOrClearTextChanged));

		public static readonly DependencyProperty ButtonCommandParameterProperty = DependencyProperty.RegisterAttached("ButtonCommandParameter", typeof(object), typeof(TextFieldAssist), new FrameworkPropertyMetadata(null));

		public static readonly DependencyProperty SelectAllOnFocusProperty = DependencyProperty.RegisterAttached("SelectAllOnFocus", typeof(bool), typeof(TextFieldAssist), new FrameworkPropertyMetadata(false));

		public static readonly DependencyProperty IsMonitoringProperty = DependencyProperty.RegisterAttached("IsMonitoring", typeof(bool), typeof(TextFieldAssist), new UIPropertyMetadata(false, OnIsMonitoringChanged));

		public static void SetTextBoxViewMargin(DependencyObject element, Thickness value)
		{
			element.SetValue(TextBoxViewMarginProperty, value);
		}

		public static Thickness GetTextBoxViewMargin(DependencyObject element)
		{
			return (Thickness)element.GetValue(TextBoxViewMarginProperty);
		}

		public static void SetDecorationVisibility(DependencyObject element, Visibility value)
		{
			element.SetValue(DecorationVisibilityProperty, value);
		}

		public static Visibility GetDecorationVisibility(DependencyObject element)
		{
			return (Visibility)element.GetValue(DecorationVisibilityProperty);
		}

		[Category("WpfThemes")]
		public static bool GetClearTextButton(DependencyObject d)
		{
			return (bool)d.GetValue(ClearTextButtonProperty);
		}

		public static void SetClearTextButton(DependencyObject obj, bool value)
		{
			obj.SetValue(ClearTextButtonProperty, value);
		}

		[Category("WpfThemes")]
		[AttachedPropertyBrowsableForType(typeof(TextBoxBase))]
		[AttachedPropertyBrowsableForType(typeof(PasswordBox))]
		[AttachedPropertyBrowsableForType(typeof(ComboBox))]
		[AttachedPropertyBrowsableForType(typeof(DatePicker))]
		public static bool GetHasText(DependencyObject obj)
		{
			return (bool)obj.GetValue(HasTextProperty);
		}

		public static void SetHasText(DependencyObject obj, bool value)
		{
			obj.SetValue(HasTextProperty, value);
		}

		[Category("WpfThemes")]
		[AttachedPropertyBrowsableForType(typeof(ButtonBase))]
		public static bool GetIsClearTextButtonBehaviorEnabled(Button d)
		{
			return (bool)d.GetValue(IsClearTextButtonBehaviorEnabledProperty);
		}

		[AttachedPropertyBrowsableForType(typeof(ButtonBase))]
		public static void SetIsClearTextButtonBehaviorEnabled(Button obj, bool value)
		{
			obj.SetValue(IsClearTextButtonBehaviorEnabledProperty, value);
		}

		[Category("WpfThemes")]
		public static ICommand GetButtonCommand(DependencyObject d)
		{
			return (ICommand)d.GetValue(ButtonCommandProperty);
		}

		public static void SetButtonCommand(DependencyObject obj, ICommand value)
		{
			obj.SetValue(ButtonCommandProperty, value);
		}

		[Category("WpfThemes")]
		public static object GetButtonCommandParameter(DependencyObject d)
		{
			return d.GetValue(ButtonCommandParameterProperty);
		}

		public static void SetButtonCommandParameter(DependencyObject obj, object value)
		{
			obj.SetValue(ButtonCommandParameterProperty, value);
		}

		public static void SetSelectAllOnFocus(DependencyObject obj, bool value)
		{
			obj.SetValue(SelectAllOnFocusProperty, value);
		}

		public static bool GetSelectAllOnFocus(DependencyObject obj)
		{
			return (bool)obj.GetValue(SelectAllOnFocusProperty);
		}

		public static void SetIsMonitoring(DependencyObject obj, bool value)
		{
			obj.SetValue(IsMonitoringProperty, value);
		}

		private static void ApplyTextBoxViewMargin(Control textBox, Thickness margin)
		{
			if (!margin.Equals(new Thickness(double.NegativeInfinity)) && textBox.Template != null)
			{
				ScrollViewer obj = textBox.Template.FindName("PART_ContentHost", textBox) as ScrollViewer;
				FrameworkElement frameworkElement = ((obj != null) ? obj.Content : null) as FrameworkElement;
				if (frameworkElement != null)
				{
					frameworkElement.Margin = margin;
				}
			}
		}

		private static void TextBoxViewMarginPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
		{
			Control control = dependencyObject as Control;
			if (control != null)
			{
				if (control.IsLoaded)
				{
					ApplyTextBoxViewMargin(control, (Thickness)dependencyPropertyChangedEventArgs.NewValue);
				}
				control.Loaded += delegate(object sender, RoutedEventArgs _)
				{
					Control control2 = (Control)sender;
					ApplyTextBoxViewMargin(control2, GetTextBoxViewMargin(control2));
				};
			}
		}

		private static void ButtonCommandOrClearTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			TextBox textBox = d as TextBox;
			if (textBox != null)
			{
				textBox.Loaded -= TextChanged;
				textBox.Loaded += TextChanged;
				if (textBox.IsLoaded)
				{
					TextChanged(textBox, new RoutedEventArgs());
				}
			}
			ComboBox comboBox = d as ComboBox;
			if (comboBox != null)
			{
				comboBox.Loaded -= ComboBoxLoaded;
				comboBox.Loaded += ComboBoxLoaded;
				if (comboBox.IsLoaded)
				{
					ComboBoxLoaded(comboBox, new RoutedEventArgs());
				}
			}
		}

		private static void IsClearTextButtonBehaviorEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			Button button = d as Button;
			if (e.OldValue != e.NewValue && button != null)
			{
				button.Click -= ButtonClicked;
				if ((bool)e.NewValue)
				{
					button.Click += ButtonClicked;
				}
			}
		}

		public static void ButtonClicked(object sender, RoutedEventArgs e)
		{
			Button child = (Button)sender;
			DependencyObject dependencyObject = child.GetAncestors().FirstOrDefault((DependencyObject a) => a is TextBox || a is ComboBox);
			ICommand buttonCommand = GetButtonCommand(dependencyObject);
			object parameter = GetButtonCommandParameter(dependencyObject) ?? dependencyObject;
			if (buttonCommand != null && buttonCommand.CanExecute(parameter))
			{
				buttonCommand.Execute(parameter);
			}
			if (!GetClearTextButton(dependencyObject))
			{
				return;
			}
			if (dependencyObject is TextBox)
			{
				((TextBox)dependencyObject).Clear();
				BindingExpression bindingExpression = ((TextBox)dependencyObject).GetBindingExpression(TextBox.TextProperty);
				if (bindingExpression != null)
				{
					bindingExpression.UpdateSource();
				}
			}
			else
			{
				if (!(dependencyObject is ComboBox))
				{
					return;
				}
				if (((ComboBox)dependencyObject).IsEditable)
				{
					((ComboBox)dependencyObject).Text = string.Empty;
					BindingExpression bindingExpression2 = ((ComboBox)dependencyObject).GetBindingExpression(ComboBox.TextProperty);
					if (bindingExpression2 != null)
					{
						bindingExpression2.UpdateSource();
					}
				}
				((ComboBox)dependencyObject).SelectedItem = null;
				BindingExpression bindingExpression3 = ((ComboBox)dependencyObject).GetBindingExpression(Selector.SelectedItemProperty);
				if (bindingExpression3 != null)
				{
					bindingExpression3.UpdateSource();
				}
			}
		}

		private static void TextChanged(object sender, RoutedEventArgs e)
		{
			SetTextLength(sender as TextBox, (TextBox textBox) => textBox.Text.Length);
		}

		private static void ComboBoxLoaded(object sender, RoutedEventArgs e)
		{
			ComboBox comboBox = sender as ComboBox;
			if (comboBox != null)
			{
				comboBox.SetValue(HasTextProperty, !string.IsNullOrWhiteSpace(comboBox.Text) || comboBox.SelectedItem != null);
			}
		}

		private static void SetTextLength<TDependencyObject>(TDependencyObject sender, Func<TDependencyObject, int> funcTextLength) where TDependencyObject : DependencyObject
		{
			if (sender != null)
			{
				int num = funcTextLength(sender);
				sender.SetValue(TextLengthProperty, num);
				sender.SetValue(HasTextProperty, num >= 1);
			}
		}

		private static void OnIsMonitoringChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (!(d is TextBox))
			{
				return;
			}
			TextBox txtBox = (TextBox)d;
			if ((bool)e.NewValue)
			{
				txtBox.BeginInvoke(delegate
				{
					TextChanged(txtBox, new TextChangedEventArgs(TextBoxBase.TextChangedEvent, UndoAction.None));
				});
				txtBox.TextChanged += TextChanged;
				txtBox.GotFocus += TextBoxGotFocus;
			}
			else
			{
				txtBox.TextChanged -= TextChanged;
				txtBox.GotFocus -= TextBoxGotFocus;
			}
		}

		private static void TextBoxGotFocus(object sender, RoutedEventArgs e)
		{
			ControlGotFocus(sender as TextBox, delegate(TextBox textBox)
			{
				textBox.SelectAll();
			});
		}

		private static void ControlGotFocus<TDependencyObject>(TDependencyObject sender, Action<TDependencyObject> action) where TDependencyObject : DependencyObject
		{
			if (sender != null && GetSelectAllOnFocus(sender))
			{
				sender.Dispatcher.BeginInvoke(action, sender);
			}
		}
	}
}
