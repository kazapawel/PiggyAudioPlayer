namespace PiggyAudioPlayer.Core.ViewModels.Interfaces
{
    public interface IAudioPlayerService
    {
        double Volume { get; set; }
        double AudioPosition { get; set; }
        TimeSpan AudioCurrentTime { get; set; }
        TimeSpan AudioTotalTime { get; set; }
        Task LoadAudioAsync(string path); // maybe initializeasync
        void PlayAudio(string path, double volume);
        void PauseAudio();
        void ResumeAudio();
        void StopAudio();

        event EventHandler AudioEnded;
    }
}