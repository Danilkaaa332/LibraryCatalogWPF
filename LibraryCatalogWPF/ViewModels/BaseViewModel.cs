using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace LibraryCatalogWPF.ViewModels
{
    /// <summary>
    /// Базовый класс для ViewModel. Реализует интерфейс INotifyPropertyChanged
    /// для уведомления представления об изменениях свойств.
    /// </summary>
    public class BaseViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// Событие, уведомляющее об изменении свойства.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Вызывает событие PropertyChanged для указанного свойства.
        /// </summary>
        /// <param name="propertyName">Имя изменённого свойства (заполняется автоматически).</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}