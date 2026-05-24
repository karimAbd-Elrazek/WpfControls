using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace WpfThemes.Controls
{
	public static class ComboBoxAssist
	{
		private static bool _sInSelectionChange;

		public static readonly DependencyProperty ClassicModeProperty = DependencyProperty.RegisterAttached("ClassicMode", typeof(bool), typeof(ComboBoxAssist), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

		public static readonly DependencyProperty ShowSelectedItemProperty = DependencyProperty.RegisterAttached("ShowSelectedItem", typeof(bool), typeof(ComboBoxAssist), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

		public static readonly DependencyProperty PopUpBackgroundProperty = DependencyProperty.RegisterAttached("PopUpBackground", typeof(Brush), typeof(ComboBoxAssist), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

		public static readonly DependencyProperty IsBorderlessProperty = DependencyProperty.RegisterAttached("IsBorderless", typeof(bool), typeof(ComboBoxAssist), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

		public static readonly DependencyProperty CommitOnEnterProperty = DependencyProperty.RegisterAttached("CommitOnEnter", typeof(bool), typeof(ComboBoxAssist), new PropertyMetadata(false, OnCommitOnEnterChanged));

		public static bool GetClassicMode(DependencyObject element)
		{
			return (bool)element.GetValue(ClassicModeProperty);
		}

		public static void SetClassicMode(DependencyObject element, object value)
		{
			element.SetValue(ClassicModeProperty, value);
		}

		public static bool GetShowSelectedItem(DependencyObject element)
		{
			return (bool)element.GetValue(ShowSelectedItemProperty);
		}

		public static void SetShowSelectedItem(DependencyObject element, object value)
		{
			element.SetValue(ShowSelectedItemProperty, value);
		}

		public static Brush GetPopUpBackground(DependencyObject element)
		{
			return (Brush)element.GetValue(PopUpBackgroundProperty);
		}

		public static void SetPopUpBackground(DependencyObject element, object value)
		{
			element.SetValue(PopUpBackgroundProperty, value);
		}

		public static bool GetIsBorderless(DependencyObject element)
		{
			return (bool)element.GetValue(IsBorderlessProperty);
		}

		public static void SetIsBorderless(DependencyObject element, object value)
		{
			element.SetValue(IsBorderlessProperty, value);
		}

		public static bool GetCommitOnEnter(ComboBox control)
		{
			return (bool)control.GetValue(CommitOnEnterProperty);
		}

		public static void SetCommitOnEnter(ComboBox control, bool value)
		{
			control.SetValue(CommitOnEnterProperty, value);
		}

		private static void OnCommitOnEnterChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
		{
			ComboBox comboBox = sender as ComboBox;
			if (comboBox != null)
			{
				if ((bool)e.OldValue)
				{
					comboBox.KeyUp -= ComboBox_KeyUp;
					comboBox.SelectionChanged -= ComboBox_SelectionChanged;
				}
				if ((bool)e.NewValue)
				{
					comboBox.KeyUp += ComboBox_KeyUp;
					comboBox.SelectionChanged += ComboBox_SelectionChanged;
				}
			}
		}

		private static void ComboBox_KeyUp(object sender, KeyEventArgs e)
		{
			ComboBox comboBox = sender as ComboBox;
			if (comboBox != null && e.Key == Key.Return)
			{
				BindingExpression bindingExpression = comboBox.GetBindingExpression(ComboBox.TextProperty);
				if (bindingExpression != null)
				{
					bindingExpression.UpdateSource();
				}
				e.Handled = true;
			}
		}

		private static void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (!_sInSelectionChange)
			{
				DependencyPropertyDescriptor dependencyPropertyDescriptor = DependencyPropertyDescriptor.FromProperty(ComboBox.TextProperty, typeof(ComboBox));
				dependencyPropertyDescriptor.AddValueChanged(sender, ComboBox_TextChanged);
				_sInSelectionChange = true;
			}
		}

		private static void ComboBox_TextChanged(object sender, EventArgs e)
		{
			DependencyPropertyDescriptor dependencyPropertyDescriptor = DependencyPropertyDescriptor.FromProperty(ComboBox.TextProperty, typeof(ComboBox));
			dependencyPropertyDescriptor.RemoveValueChanged(sender, ComboBox_TextChanged);
			ComboBox comboBox = sender as ComboBox;
			if (comboBox == null || !_sInSelectionChange)
			{
				return;
			}
			_sInSelectionChange = false;
			if (comboBox.IsDropDownOpen)
			{
				BindingExpression bindingExpression = comboBox.GetBindingExpression(ComboBox.TextProperty);
				if (bindingExpression != null)
				{
					bindingExpression.UpdateSource();
				}
			}
		}
	}
}
