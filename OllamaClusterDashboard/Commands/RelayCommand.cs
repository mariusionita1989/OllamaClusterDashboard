using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace OllamaClusterDashboard.Commands
{
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged;

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public void Execute(object? parameter) => _execute(parameter);

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
