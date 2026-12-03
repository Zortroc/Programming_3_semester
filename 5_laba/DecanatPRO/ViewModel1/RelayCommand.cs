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

        private Action _execute;

        /// <summary>
        /// Создаёт команду, которая всегда доступна для выполнения.
        /// </summary>
        /// <param name="Execute">Метод, выполняемый при вызове команды.</param>


        /// <summary>
        /// Создаёт команду с дополнительной проверкой возможности выполнения.
        /// </summary>
        /// <param name="Execute">Метод, выполняемый при вызове команды.</param>
        public RelayCommand(Action Execute)
        {
            _execute = Execute;
        }
        /// <inheritdoc/>
        public void Execute(object parameter)
        {
            _execute();
        }
        /// <inheritdoc/>
        public bool CanExecute(object parameter)
        {
            return true;
        }
    }
}
