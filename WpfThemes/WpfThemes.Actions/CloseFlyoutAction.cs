using System.Windows;
using System.Windows.Input;
using Microsoft.Xaml.Behaviors;
using WpfThemes.Controls;

namespace WpfThemes.Actions
{
	public class CloseFlyoutAction : CommandTriggerAction
	{
		private Flyout associatedFlyout;

		private Flyout AssociatedFlyout
		{
			get
			{
				return associatedFlyout ?? (associatedFlyout = base.AssociatedObject.TryFindParent<Flyout>());
			}
		}

		protected override void Invoke(object parameter)
		{
			if (base.AssociatedObject == null || (base.AssociatedObject != null && !base.AssociatedObject.IsEnabled))
			{
				return;
			}
			ICommand command = base.Command;
			if (command != null)
			{
				object commandParameter = GetCommandParameter();
				if (command.CanExecute(commandParameter))
				{
					command.Execute(commandParameter);
				}
			}
			else
			{
				Flyout flyout = AssociatedFlyout;
				if (flyout != null)
				{
					flyout.SetCurrentValue(Flyout.IsOpenProperty, false);
				}
			}
		}

		protected override object GetCommandParameter()
		{
			return base.CommandParameter ?? AssociatedFlyout;
		}
	}
}
