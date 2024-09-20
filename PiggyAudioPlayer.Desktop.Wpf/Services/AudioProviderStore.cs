namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class AudioProviderStore
    {
        public string LoadedAudioPath { get; set; }

        public event Action LoadedTrackChanged;

        public void LoadedTrackChangedPublish()
        {
            LoadedTrackChanged?.Invoke();
        }
    }
}
