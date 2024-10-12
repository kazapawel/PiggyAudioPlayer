using AudioPlayerEngine;
using System.Windows;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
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

    public class AudioPlayerService : IDisposable
    {
        private readonly NAudioWrapper _naudio;
        private AudioPlayerState _audioPlayerState;
        private double _volume;
        private long _cachedLength; // this is for caching and slightly better performance maybe

        public bool IsPlaying => _audioPlayerState == AudioPlayerState.Playing;
        public bool IsStopped => _audioPlayerState == AudioPlayerState.Stopped;
        public bool IsPaused => _audioPlayerState == AudioPlayerState.Paused;

        public bool IsReading { get; set; }

        // or maybe AudioPlaybackChanged
        public event Action AudioPlaybackStarted;
        public event Action AudioPlaybackStartedPreview;
        public event Action AudioPlaybackPaused;
        public event Action AudioPlaybackStopped;
        public event Action AudioPlaybackStoppedPreview;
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
            try
            {
                AudioPlaybackStartedPreview?.Invoke();

                _audioPlayerState = AudioPlayerState.Playing;
                _naudio.PlayAudio(path, (float)(_volume / 100));
                _cachedLength = _naudio.GetAudioLength(); // caching

                AudioPlaybackStarted?.Invoke();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
            }
        }

        public async Task PlayAudioAsync(string path)
        {
            // get parameters: path, volume, device_number, latency
            try
            {
                AudioPlaybackStartedPreview?.Invoke();

                _audioPlayerState = AudioPlayerState.Playing;
                await Task.Run(() => _naudio.PlayAudio(path, (float)(_volume / 100)));
                _cachedLength = _naudio.GetAudioLength(); // caching

                AudioPlaybackStarted?.Invoke();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
                //throw;
            }
        }

        public void PauseAudio()
        {
            _audioPlayerState = AudioPlayerState.Paused;
            _naudio.PauseAudio();

            AudioPlaybackPaused?.Invoke();
        }

        public void ResumeAudio()
        {
            _naudio.ResumeAudio();
            _audioPlayerState = AudioPlayerState.Playing;

            AudioPlaybackStarted?.Invoke();
        }

        public void StopAudio()
        {
            AudioPlaybackStoppedPreview?.Invoke();

            _audioPlayerState = AudioPlayerState.Stopped;
            _naudio.StopAudio();

            _cachedLength = 0; // reset cache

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

            return (double)(_naudio.GetAudioPosition() * 100) / _cachedLength;
        }

        /// <summary>
        ///     Sets stream position from 'percentage'.
        /// </summary>
        public void SetAudioPosition(double value)
        {
            _naudio.SetAudioPosition((long)value * (_cachedLength/100));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="volume"></param>
        public void SetAudioVolume(double volume)
        {
            _volume = volume;
            _naudio.SetAudioVolume((float)(_volume / 100));
        }

        private void OnAudioEnded(object? sender, EventArgs eventArgs)
        {
            _audioPlayerState = AudioPlayerState.Stopped;

            AudioPlaybackEnded?.Invoke();
        }

        public void Dispose()
        {
            _naudio.AudioEnded -= OnAudioEnded;
        }
    }
}
