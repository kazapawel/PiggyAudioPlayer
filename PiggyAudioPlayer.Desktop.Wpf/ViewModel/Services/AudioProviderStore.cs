namespace PiggyAudioPlayer.Desktop.Wpf.ViewModel.Services
{
    public class AudioProviderStore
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
