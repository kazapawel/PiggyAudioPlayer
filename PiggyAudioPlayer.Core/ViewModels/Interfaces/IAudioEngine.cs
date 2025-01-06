namespace PiggyAudioPlayer.Core.ViewModels.Interfaces
{
    public interface IAudioEngine
    {
        TimeSpan AudioCurrentTime { get; }
        long AudioLength { get; }
        long AudioPosition { get; set; }
        TimeSpan AudioTotalTime { get; }
        float Volume { set; }

        event EventHandler AudioEnded;

        //Task InitAsync();
        void PlayAudio(string path, float volume);
        Task PlayAudioAsync(string path, float volume);
        void PauseAudio();
        void ResumeAudio();
        void StopAudio();
    }
}
