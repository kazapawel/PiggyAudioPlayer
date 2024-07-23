using AudioPlayerEngine;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class LoadedAudioViewModel : ViewModelBase
    {
        private readonly AudioPlayerService _audioPlayerService;

        

        public LoadedAudioViewModel(AudioPlayerService audioPlayerService)
        {
            _audioPlayerService = audioPlayerService;
        }
    }
}
