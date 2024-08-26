using AudioPlayerEngine.Exceptions;
using NAudio.Wave;

namespace AudioPlayerEngine
{
    // Wrapper class around NAudio.
    public class AudioPlaybackService
    {
        #region PrivateFields

        private WaveOutEvent? outputDevice;
        private MediaFoundationReader? audioFileReader; // wave stream
        private bool stoppedBeforeEnd;
        private float _volume;

        #endregion
        #region PublicProperties

        /// <summary>
        ///     Triggered when audio stream reaches and end.
        /// </summary>
        public event EventHandler AudioHasEndedEvent;

        #endregion
        #region PublicMethods

        /// <summary>
        ///     Plays audio located under audio path.
        /// </summary>
        /// <exception cref="AudioPathNotSetException"></exception>
        public void PlayAudio(
            string path)
        {
            if (String.IsNullOrWhiteSpace(path))
                throw new AudioPathNotSetException();

            // do not play another audio if one is already playing
            if (outputDevice is not null || audioFileReader is not null)
                return;

            try
            {
                // creates device
                outputDevice = new WaveOutEvent { DesiredLatency = 150 };
                outputDevice.PlaybackStopped += OnPlaybackStopped;

                // creates file reader
                audioFileReader = new MediaFoundationReader(path);

                // NAudio.MM.Exception: 'NoDriver calling waveOutRestart' NAudio.MmException: 'UnspecifiedError calling waveOutOpen'
                // System.Runtime.InteropServices.COMException: 'Typ strumienia bajtów podanego adresu URL jest nieobsługiwany. (0xC00D36C4)'
                // UnspecifiedError calling waveOutOpen

                outputDevice.Init(audioFileReader);
                outputDevice.Volume = _volume;
                outputDevice.Play();
            }
            catch (Exception e)
            {
                DisposeDevices();
                return;
            }
        }

        /// <summary>
        ///     Pauses currently playing audio.
        /// </summary>
        public void PauseAudio()
        {
            if (outputDevice?.PlaybackState == PlaybackState.Playing)
                outputDevice.Pause();
        }

        /// <summary>
        /// Resumes playback of paused audio.
        /// </summary>
        public void ResumeAudio()
        {
            // unpause audio    
            if (outputDevice?.PlaybackState == PlaybackState.Paused)
                outputDevice.Play();
        }

        /// <summary>
        ///     Stops currently playing audio.
        /// </summary>
        public void StopAudio()
        {
            if (outputDevice?.PlaybackState == PlaybackState.Stopped)
                return;

            stoppedBeforeEnd = true; // flag is checked in OnPlaybackStopped
            outputDevice?.Stop();

            DisposeDevices();
        }

        /// <summary>
        ///     Returns stream position as a percentage (ex: 25,98/100)
        /// </summary>
        public double GetAudioPosition()
        {
            if (outputDevice is null && audioFileReader is null)
                return 0;

            var a = (double)(audioFileReader.Position * 100) / audioFileReader.Length;
            var b = (double)(audioFileReader.Position / audioFileReader.Length) * 100;
            return (double)(audioFileReader.Position * 100) / audioFileReader.Length;
        }

        /// <summary>
        ///     Sets stream position from 'percentage'.
        /// </summary>
        public void SetAudioPosition(double value)
        {
            if (outputDevice != null && audioFileReader != null)
                audioFileReader.Position = (long)value * (audioFileReader.Length / 100);
        }

        /// <summary>
        ///     Gets current time of stream which is playing.
        /// </summary>
        public TimeSpan GetAudioCurrentTime()
        {
            return audioFileReader != null
                ? audioFileReader.CurrentTime
                : TimeSpan.Zero;
        }

        /// <summary>
        ///     Gets total time of stream which is playing.
        /// </summary>
        public TimeSpan GetAudioTotalTime()
        {
            return audioFileReader != null
                ? audioFileReader.TotalTime
                : TimeSpan.Zero;
        }

        /// <summary>
        ///     Sets output device volume.
        /// </summary>
        public void SetAudioVolume(double volume)
        {
            _volume = (float)(volume / 100);

            if (outputDevice is not null)
                outputDevice.Volume = _volume;
        }

        #endregion
        #region PrivateMethods

        private void OnPlaybackStopped(object? sender, EventArgs e)
        {
            // if audio stream reached it's end - raises an event
            if (!stoppedBeforeEnd)
            {
                // it is important to dispose before raising an event
                DisposeDevices();
                AudioHasEndedEvent?.Invoke(this, null);
            }
            else
                stoppedBeforeEnd = false;
        }

        private void DisposeDevices()
        {
            if (outputDevice is null && audioFileReader is null)
                return;

            outputDevice.PlaybackStopped -= OnPlaybackStopped;
            outputDevice?.Dispose();
            outputDevice = null;
            audioFileReader?.Dispose();
            audioFileReader = null;
        }

        #endregion
    }
}
