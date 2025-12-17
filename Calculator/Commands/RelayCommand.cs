using System.Windows.Input;

namespace Calculator.Commands;

public class RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null) : ICommand
{
    /// <summary>
    /// Validates if a WPF container can execute an action.
    /// </summary>
    /// <param name="parameter">The parameter to validate against.</param>
    /// <returns>Access to function execution.</returns>
    public bool CanExecute(object? parameter) => canExecute?.Invoke(parameter) ?? true;

    /// <summary>
    /// The function allowed to execute by the CanExecute method.
    /// </summary>
    /// <param name="parameter">The function to execute</param>
    public void Execute(object? parameter) => execute(parameter);

    public event EventHandler? CanExecuteChanged;
    
    /// <summary>
    /// Re-executes an event if the method changes.
    /// </summary>
    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}