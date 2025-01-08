namespace PiggyAudioPlayer.Core.ViewModels.Communication
{
    public class AudioPlayerEventService
    {
        public event Action RequestFirstTrackEvent;
        public event Action RequestNextTrackEvent;
        public event Action RequestPreviousTrackEvent;
        public event Action RequestRandomTrackEvent;

        public event Action AudioPlaybackStarted;
        public event Action AudioPlaybackStartedPreview;
        public event Action AudioPlaybackPaused;
        public event Action AudioPlaybackStopped;
        public event Action AudioPlaybackStoppedPreview;
        public event Action AudioPlaybackEnded;

        public void PublishRequestFirstTrackEvent() => RequestFirstTrackEvent?.Invoke();
        public void PublishRequestNextTrackEvent() => RequestNextTrackEvent?.Invoke();
        public void PublishRequestPreviousTrackEvent() => RequestPreviousTrackEvent?.Invoke();
        public void PublishRequestRandomTrackEvent() => RequestRandomTrackEvent?.Invoke();

        public void PublishAudioPlaybackStarted() => AudioPlaybackStarted?.Invoke();
        public void PublishAudioPlaybackStartedPreview() => AudioPlaybackStartedPreview?.Invoke();
        public void PublishAudioPlaybackPaused() => AudioPlaybackPaused?.Invoke();
        public void PublishAudioPlaybackStopped() => AudioPlaybackStopped?.Invoke();
        public void PublishAudioPlaybackStoppedPreview() => AudioPlaybackStoppedPreview?.Invoke();
        public void PublishAudioPlaybackEnded() => AudioPlaybackEnded?.Invoke();
    }
}
