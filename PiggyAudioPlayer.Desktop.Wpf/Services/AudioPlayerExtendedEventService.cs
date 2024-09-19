namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class AudioPlayerExtendedEventService
    {
        public event Action RequestNextTrackEvent;

        public void RequestNextTrackEventPublish()
        {
            RequestNextTrackEvent?.Invoke();
        }
    }
}
