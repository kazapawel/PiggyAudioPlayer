namespace PiggyAudioPlayer.Core.ViewModels.Interfaces
{
    public interface IAudioPlayerService
    {
        double Volume { get; set; }
        double Position { get; set; }
        TimeSpan CurrentTime { get;}
        TimeSpan TotalTime { get; }
        Task LoadAudioAsync(string path); // maybe initialize async
        void PlayAudio();
        void PauseAudio();
        void ResumeAudio();
        void StopAudio();

        event EventHandler AudioEnded;
    }
}