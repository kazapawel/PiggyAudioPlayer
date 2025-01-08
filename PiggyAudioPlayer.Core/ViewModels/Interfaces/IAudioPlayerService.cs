namespace PiggyAudioPlayer.Core.ViewModels.Interfaces
{
    public interface IAudioPlayerService
    {
        TimeSpan GetAudioCurrentTime();
        double GetAudioPosition();
        TimeSpan GetAudioTotalTime();
        double GetAudioVolume();
        void PauseAudio();
        void PlayAudio(string path);
        Task PlayAudioAsync(string path);
        void ResumeAudio();
        void SetAudioPosition(double value);
        void SetAudioVolume(double volume);
        void StopAudio();
    }
}