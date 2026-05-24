using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using Microsoft.Xaml.Behaviors;
using WpfThemes.Controls;

namespace WpfThemes.Behaviours
{
	internal class PasswordBoxBindingBehavior : Behavior<PasswordBox>
	{
		public static readonly DependencyProperty PasswordProperty = DependencyProperty.RegisterAttached("Password", typeof(string), typeof(PasswordBoxBindingBehavior), new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnPasswordPropertyChanged));

		private static readonly DependencyProperty IsChangingProperty = DependencyProperty.RegisterAttached("IsChanging", typeof(bool), typeof(PasswordBoxBindingBehavior), new UIPropertyMetadata(false));

		private static readonly DependencyProperty SelectionProperty = DependencyProperty.RegisterAttached("Selection", typeof(TextSelection), typeof(PasswordBoxBindingBehavior), new UIPropertyMetadata((object)null));

		private static readonly DependencyProperty RevealedPasswordTextBoxProperty = DependencyProperty.RegisterAttached("RevealedPasswordTextBox", typeof(TextBox), typeof(PasswordBoxBindingBehavior), new UIPropertyMetadata((object)null));

		[Category("WpfThemes")]
		public static string GetPassword(DependencyObject dpo)
		{
			return (string)dpo.GetValue(PasswordProperty);
		}

		public static void SetPassword(DependencyObject dpo, string value)
		{
			dpo.SetValue(PasswordProperty, value);
		}

		private static void OnPasswordPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
		{
			PasswordBox passwordBox = sender as PasswordBox;
			if (passwordBox != null)
			{
				passwordBox.PasswordChanged -= PasswordBoxPasswordChanged;
				if (!GetIsChanging(passwordBox))
				{
					passwordBox.Password = (string)e.NewValue;
				}
				passwordBox.PasswordChanged += PasswordBoxPasswordChanged;
			}
		}

		private static void PasswordBoxPasswordChanged(object sender, RoutedEventArgs e)
		{
			PasswordBox passwordBox = (PasswordBox)sender;
			SetIsChanging(passwordBox, true);
			SetPassword(passwordBox, passwordBox.Password);
			SetIsChanging(passwordBox, false);
		}

		private static void SetRevealedPasswordCaretIndex(PasswordBox passwordBox)
		{
			TextBox revealedPasswordTextBox = GetRevealedPasswordTextBox(passwordBox);
			if (revealedPasswordTextBox != null)
			{
				int passwordBoxCaretPosition = GetPasswordBoxCaretPosition(passwordBox);
				revealedPasswordTextBox.CaretIndex = passwordBoxCaretPosition;
			}
		}

		private static int GetPasswordBoxCaretPosition(PasswordBox passwordBox)
		{
			TextSelection selection = GetSelection(passwordBox);
			Type type = ((selection != null) ? selection.GetType().GetInterfaces().FirstOrDefault((Type i) => i.Name == "ITextRange") : null);
			object obj;
			if ((object)type == null)
			{
				obj = null;
			}
			else
			{
				PropertyInfo property = type.GetProperty("Start");
				if ((object)property == null)
				{
					obj = null;
				}
				else
				{
					MethodInfo getMethod = property.GetGetMethod();
					obj = (((object)getMethod != null) ? getMethod.Invoke(selection, null) : null);
				}
			}
			object obj2 = obj;
			object obj3;
			if (obj2 == null)
			{
				obj3 = null;
			}
			else
			{
				PropertyInfo property2 = obj2.GetType().GetProperty("Offset", BindingFlags.Instance | BindingFlags.NonPublic);
				obj3 = (((object)property2 != null) ? property2.GetValue(obj2, null) : null);
			}
			return (obj3 as int?) ?? 0;
		}

		protected override void OnAttached()
		{
			base.OnAttached();
			base.AssociatedObject.PasswordChanged += PasswordBoxPasswordChanged;
			base.AssociatedObject.Loaded += PasswordBoxLoaded;
			TextSelection selection = GetSelection(base.AssociatedObject);
			if (selection != null)
			{
				selection.Changed += PasswordBoxSelectionChanged;
			}
		}

		private void PasswordBoxLoaded(object sender, RoutedEventArgs e)
		{
			SetPassword(base.AssociatedObject, base.AssociatedObject.Password);
			TextBox textBox = base.AssociatedObject.FindChild<TextBox>("RevealedPassword");
			if (textBox == null)
			{
				return;
			}
			TextSelection selection = GetSelection(base.AssociatedObject);
			if (selection == null)
			{
				PropertyInfo property = base.AssociatedObject.GetType().GetProperty("Selection", BindingFlags.Instance | BindingFlags.NonPublic);
				selection = (((object)property != null) ? property.GetValue(base.AssociatedObject, null) : null) as TextSelection;
				SetSelection(base.AssociatedObject, selection);
				if (selection != null)
				{
					SetRevealedPasswordTextBox(base.AssociatedObject, textBox);
					SetRevealedPasswordCaretIndex(base.AssociatedObject);
					selection.Changed += PasswordBoxSelectionChanged;
				}
			}
		}

		private void PasswordBoxSelectionChanged(object sender, EventArgs e)
		{
			SetRevealedPasswordCaretIndex(base.AssociatedObject);
		}

		protected override void OnDetaching()
		{
			if (base.AssociatedObject != null)
			{
				TextSelection selection = GetSelection(base.AssociatedObject);
				if (selection != null)
				{
					selection.Changed -= PasswordBoxSelectionChanged;
				}
				base.AssociatedObject.Loaded -= PasswordBoxLoaded;
				base.AssociatedObject.PasswordChanged -= PasswordBoxPasswordChanged;
			}
			base.OnDetaching();
		}

		private static bool GetIsChanging(DependencyObject obj)
		{
			return (bool)obj.GetValue(IsChangingProperty);
		}

		private static void SetIsChanging(DependencyObject obj, bool value)
		{
			obj.SetValue(IsChangingProperty, value);
		}

		private static TextSelection GetSelection(DependencyObject obj)
		{
			return (TextSelection)obj.GetValue(SelectionProperty);
		}

		private static void SetSelection(DependencyObject obj, TextSelection value)
		{
			obj.SetValue(SelectionProperty, value);
		}

		private static TextBox GetRevealedPasswordTextBox(DependencyObject obj)
		{
			return (TextBox)obj.GetValue(RevealedPasswordTextBoxProperty);
		}

		private static void SetRevealedPasswordTextBox(DependencyObject obj, TextBox value)
		{
			obj.SetValue(RevealedPasswordTextBoxProperty, value);
		}
	}
}
