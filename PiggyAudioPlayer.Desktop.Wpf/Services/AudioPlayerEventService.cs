namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class AudioPlayerEventService
    {
        public event Action AudioPlayed;
        public event Action AudioStopped;

        public void PlayAudio()
        {
            AudioPlayed?.Invoke();
        }

        public void StopAudio()
        {
            AudioStopped?.Invoke();
        }
    }
}
