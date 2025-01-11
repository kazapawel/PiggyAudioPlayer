//using NAudio.Wave;
//using PiggyAudioPlayer.Core.ViewModels.Interfaces;

//namespace PiggyAudioPlayer.Infrastructure
//{
//    // Wrapper class around NAudio.
//    // Maybe change method names from audio to stream
//    public class NAudioServiceOld : IAudioEngine
//    {
//        #region PrivateFields

//        private WaveOutEvent? _outputDevice;
//        private MediaFoundationReader? _audioFileReader; // wave stream
//        private bool _stoppedBeforeEnd;

//        private MediaFoundationReader? _audioFileReader2; // wave stream
//        private CancellationTokenSource _cancellationTokenSource;
//        #endregion
//        #region Properties

//        public long AudioPosition
//        {
//            get
//            {
//                return _outputDevice is null || _audioFileReader is null
//                    ? 0
//                    : _audioFileReader.Position;
//            }
//            set
//            {
//                if (_outputDevice != null && _audioFileReader != null)
//                    _audioFileReader.Position = value;
//            }
//        }

//        public long AudioLength
//        {
//            get
//            {
//                return _outputDevice is null || _audioFileReader is null
//                    ? 0
//                    : _audioFileReader.Length;
//            }
//        }

//        public TimeSpan AudioCurrentTime
//        {
//            get
//            {
//                return _audioFileReader != null
//                    ? _audioFileReader.CurrentTime
//                    : TimeSpan.Zero;
//            }
//        }

//        public TimeSpan AudioTotalTime
//        {
//            get
//            {
//                return _audioFileReader != null
//                    ? _audioFileReader.TotalTime
//                    : TimeSpan.Zero;
//            }
//        }

//        public float Volume
//        {
//            set
//            {
//                if (_outputDevice is not null)
//                    _outputDevice.Volume = value;
//            }
//        }

//        /// <summary>
//        ///     Triggered when audio stream reaches and end.
//        /// </summary>
//        public event EventHandler AudioEnded;

//        #endregion
//        #region PlaybackMethods

//        /// <summary>
//        ///     Plays audio located under audio path.
//        /// </summary>
//        /// <exception cref="AudioPathNotSetException"></exception>
//        public void PlayAudio(string path, float volume)
//        {
//            //if (string.IsNullOrWhiteSpace(path))
//            //    throw new AudioPathNotSetException(); // maybe just argument null

//            try
//            {
//                if (_outputDevice is not null)
//                {
//                    return;
//                }

//                _outputDevice = new WaveOutEvent { DesiredLatency = 150 };
//                _outputDevice.PlaybackStopped += OnPlaybackStopped;
//                _audioFileReader = new MediaFoundationReader(path);
//                _outputDevice.Init(_audioFileReader);
//                _outputDevice.Volume = volume;
//                _outputDevice?.Play();
//            }
//            catch (Exception e)
//            {
//                // NAudio.MM.Exception: 'NoDriver calling waveOutRestart' NAudio.MmException: 'UnspecifiedError calling waveOutOpen'
//                // System.Runtime.InteropServices.COMException: 'Typ strumienia bajtów podanego adresu URL jest nieobsługiwany. (0xC00D36C4)'
//                // UnspecifiedError calling waveOutOpen

//                DisposeDevices();
//                throw;
//            }
//        }

//        /// <summary>
//        ///     What causes freeze is _outputDevice.Init() - it should probably be awaited and it is for now.
//        /// </summary>
//        /// <exception cref="AudioPathNotSetException"></exception>
//        public async Task PlayAudioAsync(string path, float volume)
//        {
//            //if (string.IsNullOrWhiteSpace(path))
//            //    throw new AudioPathNotSetException();

//            try
//            {
//                if (_outputDevice is not null)
//                {
//                    // create second wave stream and delete first
//                    //_audioFileReader2 = new MediaFoundationReader(path);
//                    //await Task.Run(Init);
//                    _cancellationTokenSource.Cancel();
//                    return;
//                }

//                _cancellationTokenSource = new CancellationTokenSource();
//                _outputDevice = new WaveOutEvent { DesiredLatency = 150 };
//                _outputDevice.PlaybackStopped += OnPlaybackStopped;
//                _audioFileReader = new MediaFoundationReader(path);

//                //await Task.Run(() => Init(_cancellationTokenSource.Token));
//                await InitAsync(_cancellationTokenSource.Token);//.ConfigureAwait(false);

//                if (_cancellationTokenSource.IsCancellationRequested)
//                    return;

//                _outputDevice.Volume = volume;
//                _outputDevice?.Play();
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

//        private void Init(CancellationToken token)
//        {
//            _outputDevice.Init(_audioFileReader);
//            //    if (token.IsCancellationRequested)
//            //    {
//            //        var a = 5;
//            //    }
//        }

//        private async Task InitAsync(CancellationToken token)
//        {
//            await Task.Run(() => _outputDevice.Init(_audioFileReader), token);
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
//        /// Resumes playback of paused audio.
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

//            _outputDevice?.Stop();

//            DisposeDevices();
//        }

//        #endregion
//        #region PrivateMethods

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