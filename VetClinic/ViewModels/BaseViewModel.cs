using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace VetClinic.ViewModels
{
    /// <summary>
    /// Базовий клас для ViewModel: реалізує INotifyPropertyChanged,
    /// щоб інтерфейс автоматично оновлювався при зміні властивостей.
    /// </summary>
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        /// <summary>Записує нове значення у поле і сповіщає інтерфейс, якщо значення змінилося.</summary>
        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
