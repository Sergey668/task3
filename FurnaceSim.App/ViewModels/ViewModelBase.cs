using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Threading;

namespace FurnaceSim.App.ViewModels
{
    /// <summary>
    /// Базовая ViewModel: реализует <see cref="INotifyPropertyChanged"/> и
    /// гарантирует, что уведомления приходят в UI‑поток (важно, так как печь
    /// меняет состояние в фоновом потоке).
    /// </summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler == null)
                return;

            Dispatcher dispatcher = Application.Current != null ? Application.Current.Dispatcher : null;

            if (dispatcher != null && !dispatcher.CheckAccess())
                dispatcher.Invoke(() => handler(this, new PropertyChangedEventArgs(propertyName)));
            else
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
