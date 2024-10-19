
namespace AudioPlayerEngine
{
    public interface IAudioEngine
    {
        event EventHandler AudioEnded;

        TimeSpan GetAudioCurrentTime();
        long GetAudioLength();
        long GetAudioPosition();
        TimeSpan GetAudioTotalTime();
        void PauseAudio();
        void PlayAudio(string path, float volume);
        void ResumeAudio();
        void SetAudioPosition(long value);
        void SetAudioVolume(float volume);
        void StopAudio();
    }
}