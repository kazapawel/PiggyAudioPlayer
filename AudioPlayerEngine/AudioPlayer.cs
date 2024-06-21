using NAudio.Wave;
using System.Diagnostics;

namespace AudioPlayerEngine
{
    // This is a service which is going to implement an interface
    // and implement different audio libraries
    public class AudioPlayer
    {
        private WaveOutEvent outputDevice;
        private MediaFoundationReader audioFileReader; // wave stream
        private double position;
        public long StreamPosition { get; set; }
        public void PlayAudio()
        {
            // for test here
            if (outputDevice?.PlaybackState == PlaybackState.Playing)
            {
                outputDevice.Pause();
                return;
            }

            // if audio is paused resumes audio // NAudio.MM.Exception: 'NoDriver calling waveOutRestart' 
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
        }

        public double GetStreamPosition()
        {
            //var t = audioFileReader.
            //var position = audioFileReader != null 
            //    ? audioFileReader.Position : 
            //    0;
            Debug.WriteLine($"Get poisiton {audioFileReader?.Position}");
            return position;
        }
        public void SetStreamPosition(double value)
        {
            Debug.WriteLine($"SET: double value is: {value}");
            position = value;
            if (outputDevice != null && audioFileReader != null)
            {
                // convert double to long first

                audioFileReader.Position = 0;
            }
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
            outputDevice?.Dispose();
            outputDevice = null;
            audioFileReader?.Dispose();
            audioFileReader = null;
        }
    }
}
