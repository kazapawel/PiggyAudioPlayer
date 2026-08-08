using PiggyAudioPlayer.Core.Models;

namespace PiggyAudioPlayer.Core.ViewModels.Communication
{
    public class AudioFileStore
    {
        private AudioFile? _audioFile;

        public event Action? LoadedTrackChanged;

        public AudioFile? AudioFile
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
