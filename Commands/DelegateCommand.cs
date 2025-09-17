using System;
using System.Windows.Input;

namespace System_Programming_DZ_3.Commands
{
    // Реализация ICommand с использованием делегатов
    public class DelegateCommand : ICommand
    {
        private readonly Action<object> _execute; // Делегат для выполнения команды
        private readonly Predicate<object> _canExecute; // Делегат для проверки возможности выполнения

        // Конструктор: принимает делегаты
        public DelegateCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        // Проверка, можно ли выполнить команду
        public bool CanExecute(object parameter) => _canExecute?.Invoke(parameter) ?? true;

        // Выполнение команды
        public void Execute(object parameter) => _execute(parameter);

        // Событие для уведомления об изменении возможности выполнения
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        // Метод для принудительного обновления состояния команды
        public void RaiseCanExecuteChanged()
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }
}
