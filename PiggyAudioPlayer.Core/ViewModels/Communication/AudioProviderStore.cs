using PiggyAudioPlayer.Core.Abstractions;

namespace PiggyAudioPlayer.Core.ViewModels.Communication
{
    public class AudioProviderStore : IAudioPathProvider
    {
        private string _path;

        public event Action LoadedTrackChanged;

        public string LoadedAudioPath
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
