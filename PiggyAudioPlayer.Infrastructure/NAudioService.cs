using NAudio.Wave;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Infrastructure
{
    public class NAudioService : IAudioPlayerService
    {
        #region PrivateFields

        private WaveOutEvent? _outputDevice;
        private MediaFoundationReader? _audioFileReader; // wave stream
        private bool _stoppedBeforeEnd;

        private float _volume;

        private MediaFoundationReader? _audioFileReader2; // wave stream
        private CancellationTokenSource _cancellationTokenSource;

        #endregion

        public event EventHandler AudioEnded;

        public async Task LoadAudioAsync(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return; // or throw exception

            try
            {
                //if (_outputDevice is not null)
                //{
                //    // create second wave stream and delete first
                //    //_audioFileReader2 = new MediaFoundationReader(path);
                //    //await Task.Run(Init);
                //    _cancellationTokenSource.Cancel();
                //    return;
                //}

                //_cancellationTokenSource = new CancellationTokenSource();
                _outputDevice = new WaveOutEvent { DesiredLatency = 150 };
                _outputDevice.PlaybackStopped += OnPlaybackStopped;
                _audioFileReader = new MediaFoundationReader(path);

                _outputDevice.Init(_audioFileReader);
                //await InitAsync(_cancellationTokenSource.Token);

                //if (_cancellationTokenSource.IsCancellationRequested)
                //    return;

                
            }
            catch (Exception e)
            {
                // NAudio.MM.Exception: 'NoDriver calling waveOutRestart' NAudio.MmException: 'UnspecifiedError calling waveOutOpen'
                // System.Runtime.InteropServices.COMException: 'Typ strumienia bajtów podanego adresu URL jest nieobsługiwany. (0xC00D36C4)'
                // UnspecifiedError calling waveOutOpen

                DisposeDevices();
                return;
                //throw;
            }
        }
        #region PlaybackMethods

        /// <summary>
        ///     Plays audio loaded into _audioFileReader.
        /// </summary>
        public void PlayAudio()
        {
            if (_outputDevice is null || _audioFileReader is null)
                return; // maybe throw init first exception

            _outputDevice.Volume = _volume;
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
        /// Resumes playback of paused audio.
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

            _outputDevice?.Stop();

            DisposeDevices();
        }

        #endregion

        #region PropertiesMethods

        public double GetAudioVolume()
        {
            return _volume;
        }

        public void SetAudioVolume(double volume)
        {
            _volume = (float)(_volume / 100);

            if (_outputDevice is null)
                return;

            _outputDevice.Volume = _volume;
        }

        public TimeSpan GetAudioCurrentTime()
        {
            throw new NotImplementedException();
        }

        public double GetAudioPosition()
        {
            throw new NotImplementedException();
        }

        public TimeSpan GetAudioTotalTime()
        {
            throw new NotImplementedException();
        }

        


        public void SetAudioPosition(double value)
        {
            throw new NotImplementedException();
        }

        

        #endregion
        #region PrivateMethods
        private async Task InitAsync(CancellationToken token)
        {
            await Task.Run(() => _outputDevice.Init(_audioFileReader), token);
        }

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
