using System;
using System.Windows.Input;

internal class Class2447 : ICommand
{
	private readonly Action action_0;

	private readonly Action<object> action_1;

	private readonly Func<bool> func_0;

	event EventHandler ICommand.CanExecuteChanged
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

	public Class2447(Action action_2, Func<bool> func_1)
	{
		action_0 = action_2;
		func_0 = func_1;
	}

	public Class2447(Action<object> action_2, Func<bool> func_1)
	{
		action_1 = action_2;
		func_0 = func_1;
	}

	bool ICommand.CanExecute(object parameter)
	{
		if (func_0 != null)
		{
			return func_0();
		}
		return true;
	}

	void ICommand.Execute(object parameter)
	{
		if (action_0 != null)
		{
			action_0();
		}
		else if (action_1 != null)
		{
			action_1(parameter);
		}
	}
}
