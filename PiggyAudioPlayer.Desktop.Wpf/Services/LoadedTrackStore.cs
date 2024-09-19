using PiggyAudioPlayer.Desktop.Wpf.Models.Domain;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class LoadedTrackStore
    {
        public AudioFile CurrentTrack { get; set; }

        public event Action LoadedTrackChanged;

        public void LoadedTrackChangedPublish()
        {
            LoadedTrackChanged?.Invoke();
        }
    }
}
