using AudioPlayerEngine.Exceptions;
using NAudio.Wave;
using System.Runtime.CompilerServices;

namespace AudioPlayerEngine
{
    // Wrapper class around NAudio.
    // Maybe change method names from audio to stream
    public class NAudioWrapper
    {
        public string TestPath { get; set; }

        #region PrivateFields

        private WaveOutEvent? outputDevice;
        private MediaFoundationReader? audioFileReader; // wave stream
        private bool stoppedBeforeEnd;

        #endregion
        #region PublicProperties

        /// <summary>
        ///     Triggered when audio stream reaches and end.
        /// </summary>
        public event EventHandler AudioEnded;

        #endregion
        #region PublicMethods

        /// <summary>
        ///     Plays audio located under audio path.
        /// </summary>
        /// <exception cref="AudioPathNotSetException"></exception>
        public void PlayAudio(string path, float volume)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new AudioPathNotSetException();

            // do not play another audio if one is already playing
            //if (outputDevice is not null || audioFileReader is not null)
            //{
            //}

            try
            {
                TestPath = path;
                // creates device
                outputDevice = new WaveOutEvent { DesiredLatency = 150 };
                outputDevice.PlaybackStopped += OnPlaybackStopped;

                // creates file reader
                audioFileReader = new MediaFoundationReader(path);
                //var reader = new Mp3FileReader(path); outputDevice.Init(reader); outputDevice.Play();
                // NAudio.MM.Exception: 'NoDriver calling waveOutRestart' NAudio.MmException: 'UnspecifiedError calling waveOutOpen'
                // System.Runtime.InteropServices.COMException: 'Typ strumienia bajtów podanego adresu URL jest nieobsługiwany. (0xC00D36C4)'
                // UnspecifiedError calling waveOutOpen

                outputDevice?.Init(audioFileReader);
                if(outputDevice is not null)
                {
                    outputDevice.Volume = volume;
                    outputDevice?.Play();
                }
                //outputDeviceMain = outputDevice1;
                //audioFileReaderMain = audioFileReader1;

                // new
                /*
                var reader = new Mp3FileReader(path);
                outputDevice = new WaveOutEvent(); // or WaveOutEvent()
                outputDevice.Init(reader);
                outputDevice.Play();*/
            }
            catch(Exception e)
            {
                DisposeDevices();
                //throw;
            }
        }

        //public Task PlayAudioAsync(string path, float volume)
        //{
        //    if (string.IsNullOrWhiteSpace(path))
        //        throw new AudioPathNotSetException();

        //    // do not play another audio if one is already playing
        //    if (outputDevice is not null || audioFileReader is not null)
        //        return Task<null>;

        //    try
        //    {
        //        // creates device
        //        outputDevice = new WaveOutEvent { DesiredLatency = 150 };
        //        outputDevice.PlaybackStopped += OnPlaybackStopped;

        //        // creates file reader
        //        audioFileReader = new MediaFoundationReader(path);
        //        //var reader = new Mp3FileReader(path); outputDevice.Init(reader); outputDevice.Play();
        //        // NAudio.MM.Exception: 'NoDriver calling waveOutRestart' NAudio.MmException: 'UnspecifiedError calling waveOutOpen'
        //        // System.Runtime.InteropServices.COMException: 'Typ strumienia bajtów podanego adresu URL jest nieobsługiwany. (0xC00D36C4)'
        //        // UnspecifiedError calling waveOutOpen

        //        //outputDevice.Init(audioFileReader);
        //        //outputDevice.Volume = volume;
        //        //outputDevice.Play();

        //        // new
        //        /*
        //        var reader = new Mp3FileReader(path);
        //        outputDevice = new WaveOutEvent(); // or WaveOutEvent()
        //        outputDevice.Init(reader);
        //        outputDevice.Play();*/
        //    }
        //    catch
        //    {
        //        DisposeDevices();
        //        throw;
        //    }
        //}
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
        ///     Gets stream position.
        /// </summary>
        public long GetAudioPosition()
        {
            return outputDevice is null || audioFileReader is null
                ? 0
                : audioFileReader.Position;
        }

        /// <summary>
        ///     Sets stream position.
        /// </summary>
        public void SetAudioPosition(long value)
        {
            if (outputDevice != null && audioFileReader != null)
                audioFileReader.Position = value;
        }

        /// <summary>
        ///     Gets stream length.
        /// </summary>
        /// <returns></returns>
        public long GetAudioLength()
        {
            return outputDevice is null || audioFileReader is null
                ? 0
                : audioFileReader.Length;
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
        public void SetAudioVolume(float volume)
        {
            if (outputDevice is not null)
                outputDevice.Volume = volume;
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
                AudioEnded?.Invoke(this, null);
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
