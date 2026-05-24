using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using Microsoft.Xaml.Behaviors;
using WpfThemes.Controls;

namespace WpfThemes.Behaviours
{
	internal class DatePickerTextBoxBehavior : Behavior<DatePickerTextBox>
	{
		protected override void OnAttached()
		{
			base.OnAttached();
			base.AssociatedObject.TextChanged += OnTextChanged;
			((DispatcherObject)(object)this).BeginInvoke(SetHasTextProperty, DispatcherPriority.Loaded);
		}

		protected override void OnDetaching()
		{
			base.AssociatedObject.TextChanged -= OnTextChanged;
			base.OnDetaching();
		}

		private void OnTextChanged(object sender, TextChangedEventArgs e)
		{
			SetHasTextProperty();
		}

		private void SetHasTextProperty()
		{
			DependencyObject templatedParent = base.AssociatedObject.TemplatedParent;
			if (templatedParent != null)
			{
				templatedParent.SetValue(TextFieldAssist.HasTextProperty, base.AssociatedObject.Text.Length > 0);
			}
		}
	}
}
