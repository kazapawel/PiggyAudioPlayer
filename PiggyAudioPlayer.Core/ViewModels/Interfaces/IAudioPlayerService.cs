namespace PiggyAudioPlayer.Core.ViewModels.Interfaces
{
    public interface IAudioPlayerService
    {
        double Volume { get; set; }
        double Position { get; set; }
        TimeSpan CurrentTime { get; set; }
        TimeSpan TotalTime { get; set; }
        Task LoadAudioAsync(string path); // maybe initialize async
        void PlayAudio(string path, double volume);
        void PauseAudio();
        void ResumeAudio();
        void StopAudio();

        event EventHandler AudioEnded;
    }
}