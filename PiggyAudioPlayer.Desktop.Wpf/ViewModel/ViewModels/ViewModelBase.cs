using System.ComponentModel;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModel.ViewModels
{
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public void NotifyPropertyChanged(string property)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
        }

        public virtual void Dispose() { }
    }
}
