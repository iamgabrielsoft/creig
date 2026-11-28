using System.Windows.Input;

namespace CreigPlay.Presentation.Commands;

public sealed class CompositeCommand : ICommand
{
    private readonly List<ICommand> _commands = new();

    public event EventHandler? CanExecuteChanged;

    public void Register(ICommand command)
    {
        _commands.Add(command);
        command.CanExecuteChanged += OnChildCanExecuteChanged;
        RaiseCanExecuteChanged();
    }

    public void Unregister(ICommand command)
    {
        if (_commands.Remove(command))
        {
            command.CanExecuteChanged -= OnChildCanExecuteChanged;
            RaiseCanExecuteChanged();
        }
    }

    public bool CanExecute(object? parameter) =>
        _commands.Count > 0 && _commands.All(c => c.CanExecute(parameter));

    public void Execute(object? parameter)
    {
        foreach (var command in _commands.ToArray())
        {
            if (command.CanExecute(parameter))
                command.Execute(parameter);
        }
    }

    private void OnChildCanExecuteChanged(object? sender, EventArgs e) => RaiseCanExecuteChanged();

    private void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
