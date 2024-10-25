
namespace AudioPlayerEngine
{
    public interface IAudioEngine
    {
        TimeSpan AudioCurrentTime { get; }
        long AudioLength { get; }
        long AudioPosition { get; set; }
        TimeSpan AudioTotalTime { get; }
        float Volume { set; }

        event EventHandler AudioEnded;

        void PauseAudio();
        void PlayAudio(string path, float volume);
        Task PlayAudioAsync(string path, float volume);
        void ResumeAudio();
        void StopAudio();
    }
}