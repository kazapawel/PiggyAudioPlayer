using PiggyAudioPlayer.Desktop.Wpf.Commands;
using System.Windows.Input;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class AudioPlayerViewModel : ViewModelBase
    {
        public ICommand PlayPauseAudioCommand => new PlayPauseAudioCommand();
    }
}
