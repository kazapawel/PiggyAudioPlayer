using NAudio.Wave;

namespace PiggyAudioPlayer.Infrastructure
{
    public class NAudioEngine
    {
        #region PrivateFields

        private WaveOutEvent? _outputDevice;
        private MediaFoundationReader? _audioFileReader;

        private bool _isLoading;
        private bool _stoppedBeforeEnd;
        //private long _cachedLength; // this is for slightly better performance

        #endregion
        #region Properties

        public double Volume
        {
            set
            {
                if (_outputDevice != null)
                    _outputDevice.Volume = (float)Math.Pow(value / 100, 2);
            }
        }

        public double Position
        {
            get
            {
                return _audioFileReader is null
                    ? 0
                    : (double)_audioFileReader.Position / _audioFileReader.Length * 100;
            }
            set
            {
                if (_audioFileReader is null)
                    return;

                _audioFileReader.Position = (long)(value * _audioFileReader.Length / 100d);
            }
        }

        public TimeSpan? CurrentTime => _audioFileReader?.CurrentTime;
        public TimeSpan? TotalTime => _audioFileReader?.TotalTime;

        public event EventHandler AudioEnded;

        #endregion
        #region PublicMethods

        public void Init(string path)
        {
            _outputDevice = new WaveOutEvent { DesiredLatency = 100 };
            _outputDevice.PlaybackStopped += OnPlaybackStopped;
            _audioFileReader = new MediaFoundationReader(path);

            _outputDevice.Init(_audioFileReader);
        }

        /// <summary>
        ///     Plays loaded audio.
        /// </summary>
        public void PlayAudio()
        {
            //_stoppedBeforeEnd = false;
            _outputDevice?.Play();
        }

        /// <summary>
        ///     Pauses currently playing audio.
        /// </summary>
        public void PauseAudio()
        {
            if (_outputDevice?.PlaybackState == PlaybackState.Playing)
                _outputDevice.Pause();
        }

        /// <summary>
        ///     Resumes playback of paused audio.
        /// </summary>
        public void ResumeAudio()
        {
            if (_outputDevice?.PlaybackState == PlaybackState.Paused)
                _outputDevice.Play();
        }

        /// <summary>
        ///     Stops currently playing audio.
        /// </summary>
        public void StopAudio()
        {
            if (_outputDevice?.PlaybackState == PlaybackState.Stopped)
                return;

            _stoppedBeforeEnd = true; // flag is checked in OnPlaybackStopped
            _outputDevice?.Stop();

            DisposeDevices();
        }

        #endregion
        #region PrivateMethods

        private void OnPlaybackStopped(object? sender, EventArgs e)
        {
            // if audio stream reached it's end - raises an event
            if (!_stoppedBeforeEnd)
            {
                // it is important to dispose before raising an event
                DisposeDevices();
                AudioEnded?.Invoke(this, null);
            }
            else
            {
                _stoppedBeforeEnd = false;
                //DisposeDevices();
            }
        }

        /// <summary>
        ///     Clean up.
        /// </summary>
        private void DisposeDevices()
        {
            if (_outputDevice is null && _audioFileReader is null)
                return;

            if (_outputDevice is not null)
                _outputDevice.PlaybackStopped -= OnPlaybackStopped;

            _outputDevice?.Dispose();
            _audioFileReader?.Dispose();

            _outputDevice = null;
            _audioFileReader = null;
        }

        #endregion
    }
}
