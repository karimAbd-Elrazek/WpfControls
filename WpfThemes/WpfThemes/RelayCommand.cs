using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace WpfThemes
{
	internal class RelayCommand : ICommand
	{
		private readonly Action _execute;

		private readonly Func<object, bool> _canExecute;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly string _003CCommandName_003Ek__BackingField;

		public string CommandName
		{
			[CompilerGenerated]
			get
			{
				return _003CCommandName_003Ek__BackingField;
			}
		}

		public event EventHandler CanExecuteChanged
		{
			add
			{
				CommandManager.RequerySuggested += value;
			}
			remove
			{
				CommandManager.RequerySuggested -= value;
			}
		}

		public RelayCommand(Action execute, Func<object, bool> canExecute = null)
		{
			_execute = execute;
			_canExecute = canExecute;
		}

		public RelayCommand(Action execute, string commandName, Func<object, bool> canExecute = null)
		{
			_execute = execute;
			_canExecute = canExecute;
			_003CCommandName_003Ek__BackingField = commandName;
		}

		public bool CanExecute(object parameter)
		{
			return _canExecute == null || _canExecute(parameter);
		}

		public void Execute(object parameter)
		{
			_execute();
		}
	}
	internal class RelayCommand<T> : ICommand
	{
		private readonly Action<T> _execute;

		private readonly Func<object, bool> _canExecute;

		public event EventHandler CanExecuteChanged
		{
			add
			{
				CommandManager.RequerySuggested += value;
			}
			remove
			{
				CommandManager.RequerySuggested -= value;
			}
		}

		public RelayCommand(Action<T> execute, Func<object, bool> canExecute = null)
		{
			_execute = execute;
			_canExecute = canExecute;
		}

		public bool CanExecute(object parameter)
		{
			return _canExecute == null || _canExecute(parameter);
		}

		public void Execute(object parameter)
		{
			_execute((T)parameter);
		}
	}
}
