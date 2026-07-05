namespace PiggyAudioPlayer.Core.Abstractions
{
    public interface IAudioPlayerService
    {
        double Volume { get; set; }
        double Position { get; set; }
        TimeSpan? CurrentTime { get;}
        TimeSpan? TotalTime { get; }
        Task<bool> LoadAudioAsync(string path);
        void PlayAudio();
        void PauseAudio();
        void ResumeAudio();
        void StopAudio();

        event Action AudioEnded;
    }
}