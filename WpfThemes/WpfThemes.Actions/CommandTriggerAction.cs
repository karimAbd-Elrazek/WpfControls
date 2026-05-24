using System;
using System.Windows;
using System.Windows.Input;
using Microsoft.Xaml.Behaviors;

namespace WpfThemes.Actions
{
	public class CommandTriggerAction : TriggerAction<FrameworkElement>
	{
		public static readonly DependencyProperty CommandProperty = DependencyProperty.Register("Command", typeof(ICommand), typeof(CommandTriggerAction), new PropertyMetadata(null, delegate(DependencyObject s, DependencyPropertyChangedEventArgs e)
		{
			OnCommandChanged(s as CommandTriggerAction, e);
		}));

		public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register("CommandParameter", typeof(object), typeof(CommandTriggerAction), new PropertyMetadata(null, delegate(DependencyObject s, DependencyPropertyChangedEventArgs _)
		{
			CommandTriggerAction commandTriggerAction = s as CommandTriggerAction;
			if (commandTriggerAction != null && commandTriggerAction.AssociatedObject != null)
			{
				commandTriggerAction.EnableDisableElement();
			}
		}));

		public ICommand Command
		{
			get
			{
				return (ICommand)((DependencyObject)(object)this).GetValue(CommandProperty);
			}
			set
			{
				((DependencyObject)(object)this).SetValue(CommandProperty, (object)value);
			}
		}

		public object CommandParameter
		{
			get
			{
				return ((DependencyObject)(object)this).GetValue(CommandParameterProperty);
			}
			set
			{
				((DependencyObject)(object)this).SetValue(CommandParameterProperty, value);
			}
		}

		protected override void OnAttached()
		{
			base.OnAttached();
			EnableDisableElement();
		}

		protected override void Invoke(object parameter)
		{
			if (base.AssociatedObject == null || (base.AssociatedObject != null && !base.AssociatedObject.IsEnabled))
			{
				return;
			}
			ICommand command = Command;
			if (command != null)
			{
				object commandParameter = GetCommandParameter();
				if (command.CanExecute(commandParameter))
				{
					command.Execute(commandParameter);
				}
			}
		}

		private static void OnCommandChanged(CommandTriggerAction action, DependencyPropertyChangedEventArgs e)
		{
			if (action != null)
			{
				if (e.OldValue != null)
				{
					((ICommand)e.OldValue).CanExecuteChanged -= action.OnCommandCanExecuteChanged;
				}
				ICommand command = (ICommand)e.NewValue;
				if (command != null)
				{
					command.CanExecuteChanged += action.OnCommandCanExecuteChanged;
				}
				action.EnableDisableElement();
			}
		}

		protected virtual object GetCommandParameter()
		{
			return CommandParameter ?? base.AssociatedObject;
		}

		private void EnableDisableElement()
		{
			if (base.AssociatedObject != null)
			{
				ICommand command = Command;
				base.AssociatedObject.SetCurrentValue(UIElement.IsEnabledProperty, command == null || command.CanExecute(GetCommandParameter()));
			}
		}

		private void OnCommandCanExecuteChanged(object sender, EventArgs e)
		{
			EnableDisableElement();
		}
	}
}
