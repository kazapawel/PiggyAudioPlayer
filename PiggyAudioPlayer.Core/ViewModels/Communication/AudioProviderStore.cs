using PiggyAudioPlayer.Core.Models;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Core.ViewModels.Communication
{
    public class AudioProviderStore : IAudioFileProvider
    {
        private AudioFile _audioFile;

        public event Action LoadedTrackChanged;

        public AudioFile AudioFile
        {
            get => _audioFile;
            set
            {
                _audioFile = value;
                LoadedTrackChanged?.Invoke();
            }
        }
    }
}
