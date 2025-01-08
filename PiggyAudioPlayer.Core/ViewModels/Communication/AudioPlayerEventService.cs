namespace PiggyAudioPlayer.Core.ViewModels.Communication
{
    public class AudioPlayerEventService
    {
        public event Action RequestFirstTrackEvent;
        public event Action RequestNextTrackEvent;
        public event Action RequestPreviousTrackEvent;
        public event Action RequestRandomTrackEvent;

        public void PublishRequestFirstTrackEvent() => RequestFirstTrackEvent?.Invoke();
        public void PublishRequestNextTrackEvent() => RequestNextTrackEvent?.Invoke();
        public void PublishRequestPreviousTrackEvent() => RequestPreviousTrackEvent?.Invoke();
        public void PublishRequestRandomTrackEvent() => RequestRandomTrackEvent?.Invoke();
    }
}
