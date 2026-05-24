using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfThemes.ColorPicker.Behaviours
{
	public class AllowableCharactersTextBoxBehavior
	{
		public static readonly DependencyProperty RegularExpressionPropertyProperty = DependencyProperty.RegisterAttached("RegularExpressionProperty", typeof(string), typeof(AllowableCharactersTextBoxBehavior), new PropertyMetadata(".*", OnRegularExpressionPropertyChanged));

		public static string GetRegularExpressionProperty(DependencyObject obj)
		{
			return (string)obj.GetValue(RegularExpressionPropertyProperty);
		}

		public static void SetRegularExpressionProperty(DependencyObject obj, string value)
		{
			obj.SetValue(RegularExpressionPropertyProperty, value);
		}

		private static void OnRegularExpressionPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			TextBox textBox = d as TextBox;
			textBox.PreviewTextInput -= UiElement_PreviewTextInput;
			string text = e.NewValue as string;
			if (text != null)
			{
				textBox.PreviewTextInput += UiElement_PreviewTextInput;
				DataObject.AddPastingHandler(textBox, OnPaste);
			}
		}

		private static void OnPaste(object sender, DataObjectPastingEventArgs e)
		{
			if (e.DataObject.GetDataPresent(DataFormats.Text))
			{
				string regularExpressionProperty = GetRegularExpressionProperty(sender as TextBox);
				string newText = Convert.ToString(e.DataObject.GetData(DataFormats.Text));
				if (!IsValid(newText, true, regularExpressionProperty))
				{
					e.CancelCommand();
				}
			}
			else
			{
				e.CancelCommand();
			}
		}

		private static bool IsValid(string newText, bool paste, string regularExpression)
		{
			return Regex.IsMatch(newText, regularExpression);
		}

		private static void UiElement_PreviewTextInput(object sender, TextCompositionEventArgs e)
		{
			string regularExpressionProperty = GetRegularExpressionProperty(sender as TextBox);
			e.Handled = !IsValid(e.Text, false, regularExpressionProperty);
		}
	}
}
