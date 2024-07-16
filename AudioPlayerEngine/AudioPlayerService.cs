using AudioPlayerEngine.Exceptions;
using NAudio.Wave;

namespace AudioPlayerEngine
{
    // Wrapper class around NAudio.
    public class AudioPlayerService
    {
        private WaveOutEvent? outputDevice;
        private MediaFoundationReader? audioFileReader; // wave stream
        private bool stoppedBeforeEnd;
        private float _volume;

        public event EventHandler AudioHasEndedEvent;
        public string AudioPath { get; set; }

        public void PlayAudio()
        {
            if (String.IsNullOrWhiteSpace(AudioPath))
                throw new AudioPathNotSetException();

            // unpause audio    // NAudio.MM.Exception: 'NoDriver calling waveOutRestart' NAudio.MmException: 'UnspecifiedError calling waveOutOpen'
            if (outputDevice?.PlaybackState == PlaybackState.Paused)
                outputDevice.Play();
            else
            {
                try
                {
                    // creates device
                    outputDevice = new WaveOutEvent
                    {
                        DesiredLatency = 150
                    };
                    outputDevice.PlaybackStopped += OnPlaybackStopped;

                    // creates file reader
                    audioFileReader = new MediaFoundationReader(AudioPath);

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
        }

        public void PauseAudio()
        {
            if (outputDevice?.PlaybackState == PlaybackState.Playing)
                outputDevice.Pause();
        }

        public void StopAudio()
        {
            if (outputDevice?.PlaybackState == PlaybackState.Stopped)
                return;

            stoppedBeforeEnd = true; // flag is checked in OnPlaybackStopped
            outputDevice?.Stop();

            DisposeDevices();
        }

        /// <summary>
        /// Returns stream position as a percentage (ex: 25,98/100)
        /// </summary>
        public double GetAudioPosition()
        {
            if (outputDevice is null && audioFileReader is null)
                return 0;

            return (double)(audioFileReader.Position * 100) / audioFileReader.Length;
        }

        /// <summary>
        /// Sets stream position from 'percentage'.
        /// </summary>
        public void SetAudioPosition(double value)
        {
            if (outputDevice != null && audioFileReader != null)
                audioFileReader.Position = (long)value * (audioFileReader.Length / 100);
        }

        /// <summary>
        /// Gets current time of stream which is playing.
        /// </summary>
        public TimeSpan GetAudioCurrentTime()
        {
            return audioFileReader != null
                ? audioFileReader.CurrentTime
                : TimeSpan.Zero;
        }

        /// <summary>
        /// Gets total time of stream which is playing.
        /// </summary>
        public TimeSpan GetAudioTotalTime()
        {
            return audioFileReader != null
                ? audioFileReader.TotalTime
                : TimeSpan.Zero;
        }

        /// <summary>
        /// Sets output device volume in range from 0 to 1.
        /// </summary>
        public void SetAudioVolume(double volume)
        {
            _volume = (float)(volume / 100);

            if (outputDevice is not null)
                outputDevice.Volume = _volume;
        }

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
            AudioPath = string.Empty; // reset audio path every time
        }
    }
}
