//using NAudio.Wave;
//using PiggyAudioPlayer.Core.ViewModels.Interfaces;

//namespace PiggyAudioPlayer.Infrastructure
//{
//    public class NAudioService : IAudioPlayerService
//    {
//        private bool _isLoading;
//        private bool _cancelInit;
//        private CancellationToken _token;
//        #region PrivateFields

//        private WaveOutEvent? _outputDevice;
//        private MediaFoundationReader? _audioFileReader; // wave stream

//        private WaveOutEvent? _outputDevice1;
//        private MediaFoundationReader? _audioFileReader1; // wave stream

//        private WaveOutEvent? _outputDevice2;
//        private MediaFoundationReader? _audioFileReader2; // wave stream

//        private bool _stoppedBeforeEnd;
//        private double _volume;
//        private long _cachedLength; // this is for slightly better performance

//        //private MediaFoundationReader? _audioFileReader2; // wave stream
//        //private CancellationTokenSource _cancellationTokenSource;

//        #endregion
//        #region Properties

//        public double Volume
//        {
//            get => _volume;
//            set
//            {
//                _volume = value;

//                if (_outputDevice is null)
//                    return;

//                _outputDevice.Volume = (float)(_volume / 100);
//            }
//        }

//        public double Position
//        {
//            get
//            {
//                return _outputDevice is null || _audioFileReader is null
//                    ? 0
//                    : (double)(_audioFileReader.Position * 100) / _cachedLength;
//            }
//            set
//            {
//                if (_outputDevice != null && _audioFileReader != null)
//                    _audioFileReader.Position = (long)value * (_cachedLength / 100);
//            }
//        }

//        public TimeSpan CurrentTime
//        {
//            get
//            {
//                return _audioFileReader != null
//                    ? _audioFileReader.CurrentTime
//                    : TimeSpan.Zero;
//            }
//        }

//        public TimeSpan TotalTime
//        {
//            get
//            {
//                return _audioFileReader != null
//                    ? _audioFileReader.TotalTime
//                    : TimeSpan.Zero;
//            }
//        }

//        public event EventHandler AudioEnded;

//        #endregion

//        #region Methods

//        /// <summary>
//        /// 
//        /// </summary>
//        /// <returns></returns>
//        public async Task LoadAudioAsync(string path)
//        {
//            if (string.IsNullOrWhiteSpace(path))
//                return; // or throw exception

//            try
//            {
//                if (_isLoading)
//                {
//                    _cancelInit = true;
//                    return;
//                }
//                //if (_outputDevice is not null)
//                //{
//                //    // create second wave stream and delete first
//                //    //_audioFileReader2 = new MediaFoundationReader(path);
//                //    //await Task.Run(Init);
//                //    _cancellationTokenSource.Cancel();
//                //    return;
//                //}

//                _outputDevice = new WaveOutEvent { DesiredLatency = 150 };
//                _outputDevice.PlaybackStopped += OnPlaybackStopped;
//                _audioFileReader = new MediaFoundationReader(path);

//                using var cancellationTokenSource = new CancellationTokenSource();
//                _token = cancellationTokenSource.Token;
//                await InitAsync(_token);

//                //_outputDevice.Init(_audioFileReader);

//                //if (_cancellationTokenSource.IsCancellationRequested)
//                //    return;


//            }
//            catch (Exception e)
//            {
//                // NAudio.MM.Exception: 'NoDriver calling waveOutRestart' NAudio.MmException: 'UnspecifiedError calling waveOutOpen'
//                // System.Runtime.InteropServices.COMException: 'Typ strumienia bajtów podanego adresu URL jest nieobsługiwany. (0xC00D36C4)'
//                // UnspecifiedError calling waveOutOpen

//                DisposeDevices();
//                return;
//                //throw;
//            }
//        }

//        /// <summary>
//        ///     Plays audio loaded into _audioFileReader.
//        /// </summary>
//        public void PlayAudio()
//        {
//            if (_outputDevice is null || _audioFileReader is null)
//                return; // maybe throw init first exception

//            _outputDevice.Volume = (float)(_volume / 100);
//            _cachedLength = _audioFileReader.Length;

//            _outputDevice?.Play();
//        }

//        /// <summary>
//        ///     Pauses currently playing audio.
//        /// </summary>
//        public void PauseAudio()
//        {
//            if (_outputDevice?.PlaybackState == PlaybackState.Playing)
//                _outputDevice.Pause();
//        }

//        /// <summary>
//        ///     Resumes playback of paused audio.
//        /// </summary>
//        public void ResumeAudio()
//        {
//            // unpause audio    
//            if (_outputDevice?.PlaybackState == PlaybackState.Paused)
//                _outputDevice.Play();
//        }

//        /// <summary>
//        ///     Stops currently playing audio.
//        /// </summary>
//        public void StopAudio()
//        {
//            if (_outputDevice?.PlaybackState == PlaybackState.Stopped)
//                return;

//            _stoppedBeforeEnd = true; // flag is checked in OnPlaybackStopped
//            _cachedLength = 0; // reset cache

//            _outputDevice?.Stop();

//            DisposeDevices();
//        }

//        #endregion

//        #region PrivateMethods
//        private async Task InitAsync(CancellationToken token)
//        {
//            _isLoading = true;
//            await Task.Run(() => _outputDevice.Init(_audioFileReader), token);
//            _isLoading = false;
//            if (_cancelInit)
//            {
//                _cancelInit = false;
//                return;
//            }
//        }

//        private void OnPlaybackStopped(object? sender, EventArgs e)
//        {
//            // if audio stream reached it's end - raises an event
//            if (!_stoppedBeforeEnd)
//            {
//                // it is important to dispose before raising an event
//                DisposeDevices();
//                AudioEnded?.Invoke(this, null);
//            }
//            else
//                _stoppedBeforeEnd = false;
//        }

//        private void DisposeDevices()
//        {
//            if (_outputDevice is null && _audioFileReader is null)
//                return;

//            if (_outputDevice is not null)
//                _outputDevice.PlaybackStopped -= OnPlaybackStopped;

//            _outputDevice?.Dispose();
//            _audioFileReader?.Dispose();

//            _outputDevice = null;
//            _audioFileReader = null;
//        }

//        #endregion
//    }
//}
