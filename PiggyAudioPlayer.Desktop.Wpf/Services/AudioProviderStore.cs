namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class AudioProviderStore
    {
        private string path;

        public event Action LoadedTrackChanged;

        public string LoadedAudioPath
        {
            get => path;
            set 
            {
                path = value;
                LoadedTrackChanged?.Invoke();
            }
        }
    }
}
