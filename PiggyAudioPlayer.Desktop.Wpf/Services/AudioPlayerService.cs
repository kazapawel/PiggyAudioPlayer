using AudioPlayerEngine;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;
using System.Runtime.CompilerServices;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    /// <summary>
    /// Temporary solution for state.
    /// </summary>
    public enum AudioPlayerState
    {
        Stopped = 0,
        Playing = 1,
        Paused = 2,
    }

    public class AudioPlayerService : IDisposable
    {
        private readonly NAudioWrapper _naudio;
        private readonly LoadedAudioStore _loadedAudioStore;
        private readonly TimerService _timerService;

        private AudioPlayerState _audioPlayerState;
        private double _volume;

        public bool IsPlaying => _audioPlayerState == AudioPlayerState.Playing;
        public bool IsStopped => _audioPlayerState == AudioPlayerState.Stopped;
        public bool IsPaused => _audioPlayerState == AudioPlayerState.Paused;

        public event Action AudioPlaybackStarted;
        public event Action AudioPlaybackStopped;

        public AudioPlayerService(NAudioWrapper naudio)
        {
            _naudio = naudio;
            _naudio.AudioHasEndedEvent += OnAudioHasEnded;
        }

        /// <summary>
        /// 
        /// </summary>
        public void PlayAudio(string path)
        {
            // get parameters: path, volume, device_number

            _audioPlayerState = AudioPlayerState.Playing;
            _naudio.PlayAudio(path, _volume);

            AudioPlaybackStarted?.Invoke();
        }

        public void PauseAudio()
        {
            _audioPlayerState = AudioPlayerState.Paused;
            _naudio.PauseAudio();
        }

        public void ResumeAudio()
        {
            _naudio.PauseAudio();
            _audioPlayerState = AudioPlayerState.Playing;
        }

        public void StopAudio()
        {
            _audioPlayerState = AudioPlayerState.Stopped;
            _naudio.StopAudio();

            AudioPlaybackStopped?.Invoke();
        }

        public TimeSpan GetAudioCurrentTime()
        {
            return _naudio.GetAudioCurrentTime();
        }

        public TimeSpan GetAudioTotalTime()
        {
            return _naudio.GetAudioTotalTime();
        }

        public double GetAudioPosition()
        {
            return _naudio.GetAudioPosition();
        }
        
        public void SetAudioPosition(double position)
        {
            _naudio.SetAudioPosition(position);
        }

        public void SetAudioVolume(double volume)
        {
            _volume = volume;
            _naudio.SetAudioVolume(volume);
        }

        private void OnAudioHasEnded(object? sender, EventArgs eventArgs)
        {
            _timerService.StopTimer();
            _audioPlayerState = AudioPlayerState.Stopped;

            //LoadedTrack = ShuffleOn
            //    ? PlaylistViewModel.GoRandomTrack()
            //    : PlaylistViewModel.GoNextTrack();

            //_audioPlayerService.PlayAudio(LoadedTrack.Path);
            //StartTimer();
            //IsStopped = IsStopped.Playing;
        }

        private void OnAudioLoaded()
        {
            // stop if audio is playing or paused
            //if (IsStopped != IsStopped.Stopped)
            //{
            //    _audioPlayerService.StopAudio();
            //    StopTimer();
            //    IsStopped = IsStopped.Stopped;

            //    _audioPlayerEventService.PublishStopAudio();
            //}

            //_audioPlayerService.PlayAudio(_loadedAudioStore.AudioPath);

            //StartTimer();
            //IsStopped = IsStopped.Playing;

            //_audioPlayerEventService.PublishPlayAudio();
        }

        public void Dispose()
        {
            _naudio.AudioHasEndedEvent -= OnAudioHasEnded;
            _loadedAudioStore.AudioLoaded -= OnAudioLoaded;
        }
    }
}
