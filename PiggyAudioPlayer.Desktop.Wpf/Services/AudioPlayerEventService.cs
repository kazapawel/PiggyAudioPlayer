namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class AudioPlayerEventService
    {
        public event Action RequestAudio;
        public event Action AudioPlayed;
        public event Action AudioStopped;

        public void PublishRequestAudio()
        {
            RequestAudio?.Invoke();
        }

        public void PublishPlayAudio()
        {
            AudioPlayed?.Invoke();
        }

        public void PublishStopAudio()
        {
            AudioStopped?.Invoke();
        }
    }
}
