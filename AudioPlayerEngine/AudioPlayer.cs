using NAudio.Wave;
using System.Diagnostics;

namespace AudioPlayerEngine
{
    // This is a service which is going to implement an interface
    // and implement different audio libraries // rename stream to track
    public class AudioPlayer
    {
        private WaveOutEvent outputDevice;
        private MediaFoundationReader audioFileReader; // wave stream

        public string AudioPath { get; set; } = "C:/mos.mp3";

        public void PlayAudio()
        {
            if (String.IsNullOrWhiteSpace(AudioPath))
                return;

            // unpause audio    // NAudio.MM.Exception: 'NoDriver calling waveOutRestart' 
            if (outputDevice?.PlaybackState == PlaybackState.Paused)
                outputDevice.Play();
            else
            {
                // creates device
                outputDevice = new WaveOutEvent();
                outputDevice.PlaybackStopped += OnPlaybackStopped;

                // creates file reader
                try
                {
                    audioFileReader = new MediaFoundationReader("C:/mos.mp3");
                    //System.Runtime.InteropServices.COMException: 'Typ strumienia bajtów podanego adresu URL jest nieobsługiwany. (0xC00D36C4)'
                }
                catch (Exception e)
                {
                    DisposeDevices();
                    return;
                }

                outputDevice.Init(audioFileReader);
                outputDevice.Play();
            }
        }

        public void PauseAudio()
        {
            if (outputDevice?.PlaybackState == PlaybackState.Playing)
                outputDevice.Pause();
        }

        public void StopAudio()
        {
            outputDevice?.Stop();
            DisposeDevices();
        }

        /// <summary>
        /// Returns stream position as a percentage (ex: 25,98/100)
        /// </summary>
        public double GetAudioPosition()
        {
            if (outputDevice == null && audioFileReader == null)
                return 0;

            double result = (double)(audioFileReader.Position*100) / (audioFileReader.Length);
            Debug.WriteLine($"GET: stream position {audioFileReader?.Position}");
            return result;
        }

        /// <summary>
        /// Sets stream position as percentage.
        /// </summary>
        public void SetAudioPosition(double value)
        {
            if (outputDevice != null && audioFileReader != null)
            {
                var position = (long) value * (audioFileReader.Length/100);
                audioFileReader.Position = position;

                Debug.WriteLine($"SET [position]: double value: {value}, stream position:{position}");
            }
        }

        public TimeSpan GetAudioCurrentTime()
        {
            var time = audioFileReader != null
                ? audioFileReader.CurrentTime
                : TimeSpan.Zero;

            return time;
        }

        public TimeSpan GetAudioTotalTime()
        {
            var time = audioFileReader != null
                ? audioFileReader.TotalTime
                : TimeSpan.Zero;
            
            return time;
        }

        private void OnPlaybackStopped(object? sender, EventArgs e)
        {
            //If audio has stopped by reaching it's end - raises an event
            //if (!StoppedBeforeEnd)
            //{
            //    //Disposes all
            //    DisposeDevices();

            //    AudioHasEndedEvent?.Invoke(this, null);
            //}

            //StoppedBeforeEnd = false;
            DisposeDevices();
        }

        private void DisposeDevices()
        {
            if (outputDevice is null && audioFileReader is null)
                return;

            outputDevice?.Dispose();
            outputDevice = null;
            audioFileReader?.Dispose();
            audioFileReader = null;
        }
    }
}
