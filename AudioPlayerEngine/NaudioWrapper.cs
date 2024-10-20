using AudioPlayerEngine.Exceptions;
using NAudio.Wave;

namespace AudioPlayerEngine
{
    // Wrapper class around NAudio.
    // Maybe change method names from audio to stream
    public class NAudioWrapper : IAudioEngine
    {
        #region PrivateFields

        private WaveOutEvent? _outputDevice;
        private MediaFoundationReader? _audioFileReader; // wave stream
        private bool _stoppedBeforeEnd;

        #endregion
        #region Properties

        public long AudioPosition
        {
            get
            {
                return _outputDevice is null || _audioFileReader is null
                    ? 0
                    : _audioFileReader.Position;
            }
            set
            {
                if (_outputDevice != null && _audioFileReader != null)
                    _audioFileReader.Position = value;
            }
        }

        public long AudioLength
        {
            get
            {
                return _outputDevice is null || _audioFileReader is null
                    ? 0
                    : _audioFileReader.Length;
            }
        }

        public TimeSpan AudioCurrentTime
        {
            get
            {
                return _audioFileReader != null
                    ? _audioFileReader.CurrentTime
                    : TimeSpan.Zero;
            }
        }

        public TimeSpan AudioTotalTime
        {
            get
            {
                return _audioFileReader != null
                    ? _audioFileReader.TotalTime
                    : TimeSpan.Zero;
            }
        }

        public float Volume
        {
            set
            {
                if (_outputDevice is not null)
                    _outputDevice.Volume = value;
            }
        }

        /// <summary>
        ///     Triggered when audio stream reaches and end.
        /// </summary>
        public event EventHandler AudioEnded;

        #endregion
        #region PlaybackMethods

        /// <summary>
        ///     Plays audio located under audio path.
        /// </summary>
        /// <exception cref="AudioPathNotSetException"></exception>
        public void PlayAudio(string path, float volume)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new AudioPathNotSetException();

            try
            {
                if (_outputDevice is not null)
                {
                    return;
                }

                _outputDevice = new WaveOutEvent { DesiredLatency = 150 };
                _outputDevice.PlaybackStopped += OnPlaybackStopped;
                _audioFileReader = new MediaFoundationReader(path);
                _outputDevice.Init(_audioFileReader);
                _outputDevice.Volume = volume;
                _outputDevice?.Play();
            }
            catch (Exception e)
            {
                // NAudio.MM.Exception: 'NoDriver calling waveOutRestart' NAudio.MmException: 'UnspecifiedError calling waveOutOpen'
                // System.Runtime.InteropServices.COMException: 'Typ strumienia bajtów podanego adresu URL jest nieobsługiwany. (0xC00D36C4)'
                // UnspecifiedError calling waveOutOpen

                DisposeDevices();
                throw;
            }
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

        /// <summary>
        ///     Gets stream position.
        /// </summary>
        //public long GetAudioPosition()
        //{
        //    return outputDevice is null || audioFileReader is null
        //        ? 0
        //        : audioFileReader.Position;
        //}

        /// <summary>
        ///     Sets stream position.
        /// </summary>
        //public void SetAudioPosition(long value)
        //{
        //    if (outputDevice != null && audioFileReader != null)
        //        audioFileReader.Position = value;
        //}

        /// <summary>
        ///     Gets stream length.
        /// </summary>
        /// <returns></returns>
        //public long GetAudioLength()
        //{
        //    return outputDevice is null || audioFileReader is null
        //        ? 0
        //        : audioFileReader.Length;
        //}

        /// <summary>
        ///     Gets current time of stream which is playing.
        /// </summary>
        //public TimeSpan GetAudioCurrentTime()
        //{
        //    return audioFileReader != null
        //        ? audioFileReader.CurrentTime
        //        : TimeSpan.Zero;
        //}

        /// <summary>
        ///     Gets total time of stream which is playing.
        /// </summary>
        //public TimeSpan GetAudioTotalTime()
        //{
        //    return audioFileReader != null
        //        ? audioFileReader.TotalTime
        //        : TimeSpan.Zero;
        //}

        /// <summary>
        ///     Sets output device volume.
        /// </summary>
        //public void SetAudioVolume(float volume)
        //{
        //    if (outputDevice is not null)
        //        outputDevice.Volume = volume;
        //}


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
