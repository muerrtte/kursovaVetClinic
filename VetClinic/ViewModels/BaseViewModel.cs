using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace VetClinic.ViewModels
{
    /// <summary>
    /// Base class for ViewModels: implements INotifyPropertyChanged,
    /// so the interface is updated automatically when a property changes.
    /// </summary>
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        /// <summary>Stores a new value in the field and notifies the interface if the value has changed.</summary>
        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
