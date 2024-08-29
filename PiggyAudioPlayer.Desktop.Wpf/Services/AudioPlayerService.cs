using AudioPlayerEngine;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class AudioPlayerService
    {
        private readonly AudioPlaybackService _audioPlaybackService;
        

        public AudioPlayerService(
            AudioPlaybackService audioPlaybackService,
            LoadedAudioStore loadedAudioStore
        )
        {
            _audioPlaybackService = audioPlaybackService;
            //_loadedAudioStore = loadedAudioStore;
        }

        public void PlayAudio(string path) { }
        public void PauseAudio() { }
        public void ResumeAudio() { }
        public void StopAudio() { }
    }
}
