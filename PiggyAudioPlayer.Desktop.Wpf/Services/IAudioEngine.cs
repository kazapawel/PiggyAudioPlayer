namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public interface IAudioEngine
    {
        event Action AudioHasEndedEvent;

        void PlayAudio(string path, double volume);
        public void PauseAudio();
        public void ResumeAudio();
        public void StopAudio();
        public double GetAudioPosition();
        public void SetAudioPosition(double value);
        public TimeSpan GetAudioCurrentTime();
        public TimeSpan GetAudioTotalTime();
        public void SetAudioVolume(double volume);
    }
}
