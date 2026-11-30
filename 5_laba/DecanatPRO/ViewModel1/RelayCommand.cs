using System;
using System.Windows.Input;

namespace ViewModel
{
    /// <summary>
    /// Представляет команду, связывающую действие с элементом управления WPF.
    /// </summary>
    public class RelayCommand : ICommand
    {
        /// <inheritdoc/>
        public event EventHandler CanExecuteChanged;

        private event Action _execute;
        private event Func<bool> _canExecute;
        /// <summary>
        /// Создаёт команду, которая всегда доступна для выполнения.
        /// </summary>
        /// <param name="Execute">Метод, выполняемый при вызове команды.</param>
        public RelayCommand(Action Execute)
        {
            _execute = Execute;
        }
        /// <summary>
        /// Создаёт команду с дополнительной проверкой возможности выполнения.
        /// </summary>
        /// <param name="Execute">Метод, выполняемый при вызове команды.</param>
        /// <param name="CanExecute">Метод, проверяющий возможность выполнения команды.</param>
        public RelayCommand(Action Execute, Func<bool> CanExecute)
        {
            _execute = Execute;
            _canExecute = CanExecute;
        }
        /// <inheritdoc/>
        public void Execute(object parameter)
        {
            _execute();
        }
        /// <inheritdoc/>
        public bool CanExecute(object parameter)
        {
            return _canExecute == null? true : _canExecute();
        }
    }
}
