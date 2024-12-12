namespace PiggyAudioPlayer.Core.Services
{
    public class AudioProviderService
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
