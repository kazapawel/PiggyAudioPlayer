namespace PiggyAudioPlayer.Core.ViewModels.Interfaces
{
    public interface IAudioPlayerService
    {
        void Initialize();
        void PlayAudio(string path, double volume);
        void PauseAudio();
        void ResumeAudio();
        void StopAudio();
        //Task PlayAudioAsync(string path);
        void SetAudioVolume(double volume);
        double GetAudioVolume();
        void SetAudioPosition(double value);
        double GetAudioPosition();
        TimeSpan GetAudioCurrentTime();
        TimeSpan GetAudioTotalTime();
    }

}