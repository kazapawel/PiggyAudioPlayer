using NAudio.Wave;

namespace PiggyAudioPlayer.Infrastructure
{
    public class NAudioEngineOld
    {
        #region PrivateFields
        
        private WaveOutEvent? _outputDevice;
        private MediaFoundationReader? _audioFileReader;
        
        private bool _isLoading;
        private bool _stoppedBeforeEnd;
        private double _volume;
        private long _cachedLength; // this is for slightly better performance

        #endregion
        #region Properties

        public long Id { get; set; }
        public bool IsLoading => _isLoading;
        public bool CancelInit { get; set; }


        public double Volume
        {
            get => _volume; // TO DO: revert exp
            set
            {
                _volume = value;

                if (_outputDevice is null)
                    return;

                _outputDevice.Volume = (float)Math.Pow(_volume / 100, 2);
            }
        }

        public double Position
        {
            get
            {
                return _outputDevice is null || _audioFileReader is null
                    ? 0
                    : (double)(_audioFileReader.Position * 100) / _cachedLength;
            }
            set
            {
                if (_outputDevice != null && _audioFileReader != null)
                    _audioFileReader.Position = (long)value * (_cachedLength / 100);
            }
        }

        public TimeSpan? CurrentTime
        {
            get
            {
                return _audioFileReader != null
                    ? _audioFileReader.CurrentTime
                    : null;
            }
        }

        public TimeSpan? TotalTime
        {
            get
            {
                return _audioFileReader != null
                    ? _audioFileReader.TotalTime
                    : null;
            }
        }

        public event EventHandler AudioEnded;

        #endregion
        #region PublicMethods

        public void CreateDevices(string path)
        {
            _outputDevice = new WaveOutEvent { DesiredLatency = 100 };
            _outputDevice.PlaybackStopped += OnPlaybackStopped;
            _audioFileReader = new MediaFoundationReader(path);
        }

        // not used right now
        //public void Init(string path)
        //{
        //    _isLoading = true;

        //    _outputDevice.Init(_audioFileReader);

        //    _isLoading = false;

        //    if (CancelInit)
        //    {
        //        CancelInit = false;
        //        DisposeDevices();
        //    }
        //}

        /// <summary>
        ///     Initializes audio.
        /// </summary>
        public async Task InitAsync(string path)
        {
            if(_outputDevice is null || _audioFileReader is null)
                return;

            _isLoading = true;

            await Task.Run(() => _outputDevice.Init(_audioFileReader)).ConfigureAwait(false); 

            _isLoading = false;

            if (CancelInit)
            {
                CancelInit = false;
                await Task.Run(DisposeDevices).ConfigureAwait(false);
            }
        }

        /// <summary>
        ///     Plays audio loaded into _audioFileReader.
        /// </summary>
        public void PlayAudio()
        {
            if (_outputDevice is null || _audioFileReader is null)
                return;

            _outputDevice.Volume = (float)Math.Pow(_volume / 100, 2);
            _cachedLength = _audioFileReader.Length;
            _stoppedBeforeEnd = false; // maybe temp fix - i hate flags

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
            // unpause audio    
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
            _cachedLength = 0; // reset cache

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
                _stoppedBeforeEnd = false;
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
