using PiggyAudioPlayer.Core.Interfaces;

namespace PiggyAudioPlayer.Core.Services
{
    /// <summary>
    ///     Enum representing audio playback state.
    /// </summary>
    public enum AudioPlayerState
    {
        Stopped = 0,
        Playing = 1,
        Paused = 2,
    }

    public class AudioPlayerService
    {
        private readonly IAudioEngine _audioEngine;
        private AudioPlayerState _audioPlayerState;
        private double _volume;
        private long _cachedLength; // this is for caching and slightly better performance maybe

        public bool IsPlaying => _audioPlayerState == AudioPlayerState.Playing;
        public bool IsStopped => _audioPlayerState == AudioPlayerState.Stopped;
        public bool IsPaused => _audioPlayerState == AudioPlayerState.Paused;

        public bool IsReading { get; set; }

        public event Action AudioPlaybackStarted;
        public event Action AudioPlaybackStartedPreview;
        public event Action AudioPlaybackPaused;
        public event Action AudioPlaybackStopped;
        public event Action AudioPlaybackStoppedPreview;
        public event Action AudioPlaybackEnded;

        public AudioPlayerService(IAudioEngine audioEngine)
        {
            _audioEngine = audioEngine;
            _audioEngine.AudioEnded += OnAudioEnded;
        }

        /// <summary>
        /// 
        /// </summary>
        public void PlayAudio(string path)
        {
            // get parameters: path, volume, device_number, latency
            AudioPlaybackStartedPreview?.Invoke();

            _audioPlayerState = AudioPlayerState.Playing;
            _audioEngine.PlayAudio(path, (float)(_volume / 100));
            _cachedLength = _audioEngine.AudioLength; // caching

            AudioPlaybackStarted?.Invoke();
        }

        /// <summary>
        /// 
        /// </summary>
        public async Task PlayAudioAsync(string path)
        {
            // get parameters: path, volume, device_number, latency
            AudioPlaybackStartedPreview?.Invoke();

            _audioPlayerState = AudioPlayerState.Playing;
            await _audioEngine.PlayAudioAsync(path, (float)(_volume / 100));
            _cachedLength = _audioEngine.AudioLength; // caching

            AudioPlaybackStarted?.Invoke();
        }

        //public async Task PlayAudioAsync(string path)
        //{
        //    // get parameters: path, volume, device_number, latency
        //    AudioPlaybackStartedPreview?.Invoke();

        //    _audioPlayerState = AudioPlayerState.Playing;

        //    await _audioEngine.InitAsync();

        //    _audioEngine.PlayAudio(path, (float)(_volume / 100));

        //    _cachedLength = _audioEngine.AudioLength; // caching

        //    AudioPlaybackStarted?.Invoke();
        //}

        public void PauseAudio()
        {
            _audioPlayerState = AudioPlayerState.Paused;
            _audioEngine.PauseAudio();

            AudioPlaybackPaused?.Invoke();
        }

        public void ResumeAudio()
        {
            _audioEngine.ResumeAudio();
            _audioPlayerState = AudioPlayerState.Playing;

            AudioPlaybackStarted?.Invoke();
        }

        public void StopAudio()
        {
            AudioPlaybackStoppedPreview?.Invoke();

            _audioPlayerState = AudioPlayerState.Stopped;
            _audioEngine.StopAudio();

            _cachedLength = 0; // reset cache

            AudioPlaybackStopped?.Invoke();
        }

        public TimeSpan GetAudioCurrentTime()
        {
            return _audioEngine.AudioCurrentTime;
        }

        public TimeSpan GetAudioTotalTime()
        {
            return _audioEngine.AudioTotalTime;
        }

        /// <summary>
        ///     Returns stream position as a percentage (ex: 25,98/100)
        /// </summary>
        public double GetAudioPosition()
        {
            if (_audioPlayerState == AudioPlayerState.Stopped)
                return 0;

            return (double)(_audioEngine.AudioPosition * 100) / _cachedLength;
        }

        /// <summary>
        ///     Sets stream position from 'percentage'.
        /// </summary>
        public void SetAudioPosition(double value)
        {
            _audioEngine.AudioPosition = (long)value * (_cachedLength / 100);
        }

        /// <summary>
        ///     Sets audio's volume from 'percentage'.
        /// </summary>
        public double GetAudioVolume()
        {
            return _volume;
        }

        /// <summary>
        ///     Sets audio's volume from 'percentage'.
        /// </summary>
        public void SetAudioVolume(double volume)
        {
            _volume = volume;
            _audioEngine.Volume = (float)(_volume / 100);
        }

        /// <summary>
        ///     Changes state and invokes AudioPlaybackEnded event.
        /// </summary>
        private void OnAudioEnded(object? sender, EventArgs eventArgs)
        {
            _audioPlayerState = AudioPlayerState.Stopped;

            AudioPlaybackEnded?.Invoke();
        }
    }
}
