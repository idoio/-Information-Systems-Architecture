using System.Windows.Input;

namespace AnimeFigures.ViewModel
{
    /// <summary>
    /// Реализация команды ICommand без параметров.
    /// Позволяет привязывать действия ViewModel к кнопкам представления через Binding,
    /// не размещая обработчики событий в code-behind окна.
    /// Не зависит от UI-фреймворка: не использует WPF CommandManager.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        /// <summary>
        /// Конструктор команды
        /// </summary>
        /// <param name="execute">Действие, выполняемое при вызове команды</param>
        /// <param name="canExecute">Условие доступности команды; если не задано — команда доступна всегда</param>
        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        /// <summary>
        /// Событие об изменении доступности команды.
        /// Подписчиком выступает механизм привязки WPF: получив уведомление,
        /// он повторно вызывает CanExecute и обновляет состояние кнопки.
        /// </summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Уведомляет представление о необходимости переоценить доступность команды.
        /// Вызывается из ViewModel при изменении состояния, влияющего на CanExecute.
        /// </summary>
        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Определяет, может ли команда быть выполнена в текущем состоянии
        /// </summary>
        /// <param name="parameter">Параметр команды (не используется)</param>
        /// <returns>True, если команда доступна</returns>
        public bool CanExecute(object? parameter)
        {
            return _canExecute == null || _canExecute();
        }

        /// <summary>
        /// Выполняет действие команды
        /// </summary>
        /// <param name="parameter">Параметр команды (не используется)</param>
        public void Execute(object? parameter)
        {
            _execute();
        }
    }
}