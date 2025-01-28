using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiggyAudioPlayer.Infrastructure
{
    public class NAudioEngine
    {
        #region PrivateFields
        
        private WaveOutEvent? _outputDevice;
        private MediaFoundationReader? _audioFileReader;
        private bool _isLoading;
        private bool _stoppedBeforeEnd;
        private double _volume;
        private long _cachedLength; // this is for slightly better performance

        #endregion

        public long Id { get; set; }
        public bool IsLoading => _isLoading;
        public bool CancelInit { get; set; }

        #region Properties

        public double Volume
        {
            get => _volume;
            set
            {
                _volume = value;

                if (_outputDevice is null)
                    return;

                _outputDevice.Volume = (float)(_volume / 100);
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

        public TimeSpan CurrentTime
        {
            get
            {
                return _audioFileReader != null
                    ? _audioFileReader.CurrentTime
                    : TimeSpan.Zero;
            }
        }

        public TimeSpan TotalTime
        {
            get
            {
                return _audioFileReader != null
                    ? _audioFileReader.TotalTime
                    : TimeSpan.Zero;
            }
        }

        public event EventHandler AudioEnded;

        #endregion

        #region Methods

        public void CreateDevices(string path)
        {
            _outputDevice = new WaveOutEvent { DesiredLatency = 150 };
            _outputDevice.PlaybackStopped += OnPlaybackStopped;
            _audioFileReader = new MediaFoundationReader(path);

        }

        public void Init(string path)
        {
            _isLoading = true;

            //_outputDevice = new WaveOutEvent { DesiredLatency = 150 };
            //_outputDevice.PlaybackStopped += OnPlaybackStopped;
            //_audioFileReader = new MediaFoundationReader(path);

            _outputDevice.Init(_audioFileReader);

            _isLoading = false;

            if (CancelInit)
            {
                CancelInit = false;
                DisposeDevices();
            }
        }


        public async Task InitAsync(string path)
        {
            _isLoading = true;
            CreateDevices(path);

            await Task.Run(() => 
            {
                _outputDevice.Init(_audioFileReader); 
                
                _isLoading = false;

                if (CancelInit)
                {
                    CancelInit = false;
                    DisposeDevices();
                }
            });
        }


        //public async Task InitAsync(string path)
        //{
        //    _isLoading = true;

        //    _outputDevice = new WaveOutEvent { DesiredLatency = 150 };
        //    _outputDevice.PlaybackStopped += OnPlaybackStopped;
        //    _audioFileReader = new MediaFoundationReader(path);

        //    await Task.Run(() => _outputDevice.Init(_audioFileReader));

        //    _isLoading = false;

        //    if (CancelInit)
        //    {
        //        CancelInit = false;
        //        DisposeDevices();
        //    }
        //}

        /// <summary>
        ///     Plays audio loaded into _audioFileReader.
        /// </summary>
        public void PlayAudio()
        {
            if (_outputDevice is null || _audioFileReader is null)
                return; // maybe throw init first exception

            _outputDevice.Volume = (float)(_volume / 100);
            _cachedLength = _audioFileReader.Length;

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
