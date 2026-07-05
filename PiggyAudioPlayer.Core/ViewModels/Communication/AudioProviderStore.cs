using PiggyAudioPlayer.Core.Models;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Core.ViewModels.Communication
{
    public class AudioProviderStore : IAudioFileProvider
    {
        private AudioFile _path;

        public event Action LoadedTrackChanged;

        public AudioFile AudioFile
        {
            get => _path;
            set
            {
                _path = value;
                LoadedTrackChanged?.Invoke();
            }
        }
    }
}
