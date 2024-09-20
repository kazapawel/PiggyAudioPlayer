namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class AudioPlayerExtendedEventService
    {
        public event Action RequestNextTrackEvent;
        public event Action RequestPreviousTrackEvent;
        public event Action RequestRandomTrackEvent;

        public void RequestNextTrackEventPublish()
        {
            RequestNextTrackEvent?.Invoke();
        }

        public void RequestPreviousTrackEventPublish()
        {
            RequestPreviousTrackEvent?.Invoke();
        }

        public void RequestRandomTrackEventPublish()
        {
            RequestRandomTrackEvent?.Invoke();
        }
    }
}
