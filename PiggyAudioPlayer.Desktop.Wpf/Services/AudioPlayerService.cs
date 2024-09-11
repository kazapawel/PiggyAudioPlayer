using AudioPlayerEngine;
using NAudio.Wave;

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
        private AudioPlayerState _audioPlayerState;
        private double _volume;

        public bool IsPlaying => _audioPlayerState == AudioPlayerState.Playing;
        public bool IsStopped => _audioPlayerState == AudioPlayerState.Stopped;
        public bool IsPaused => _audioPlayerState == AudioPlayerState.Paused;

        public event Action AudioPlaybackStarted;
        public event Action AudioPlaybackStopped;
        public event Action AudioPlaybackEnded;

        public AudioPlayerService(NAudioWrapper naudio)
        {
            _naudio = naudio;
            _naudio.AudioEnded += OnAudioEnded;
        }

        /// <summary>
        /// 
        /// </summary>
        public void PlayAudio(string path)
        {
            // get parameters: path, volume, device_number, latency

            _audioPlayerState = AudioPlayerState.Playing;
            _naudio.PlayAudio(path, (float)(_volume / 100));

            AudioPlaybackStarted?.Invoke();
        }

        public void PauseAudio()
        {
            _audioPlayerState = AudioPlayerState.Paused;
            _naudio.PauseAudio();
        }

        public void ResumeAudio()
        {
            _naudio.ResumeAudio();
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

        /// <summary>
        ///     Returns stream position as a percentage (ex: 25,98/100)
        /// </summary>
        public double GetAudioPosition()
        {
            if(_audioPlayerState == AudioPlayerState.Stopped)
                    return 0;

            var position = _naudio.GetAudioPosition();
            var length = _naudio.GetAudioLength();

            return (double)(position * 100) / length;
        }
        
        public void SetAudioPosition(double value)
        {
            var length = _naudio.GetAudioLength() / 100;
            var position = (long)value * length;

            _naudio.SetAudioPosition(position);
        }

        public void SetAudioVolume(double volume)
        {
            _volume = volume;
            _naudio.SetAudioVolume((float)(volume / 100));
        }

        private void OnAudioEnded(object? sender, EventArgs eventArgs)
        {
            _audioPlayerState = AudioPlayerState.Stopped;

            AudioPlaybackEnded?.Invoke();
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
            _naudio.AudioEnded -= OnAudioEnded;
        }
    }
}
