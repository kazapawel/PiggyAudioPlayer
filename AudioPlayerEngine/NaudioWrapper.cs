using AudioPlayerEngine.Exceptions;
using NAudio.Mixer;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace AudioPlayerEngine
{
    // Wrapper class around NAudio.
    // Maybe change method names from audio to stream
    public class NAudioWrapper
    {
        #region PrivateFields

        private WaveOutEvent? outputDevice;
        private MediaFoundationReader? audioFileReader; // wave stream
        private MixingSampleProvider? mixer;
        private bool stoppedBeforeEnd;

        private WaveOutEvent? firstDevice;
        private MediaFoundationReader? firstReader; // wave stream
        private WaveOutEvent? secondDevice;
        private MediaFoundationReader? secondReader; // wave stream

        private WaveOutEvent? tempDevice;
        private MediaFoundationReader? tempReader; // wave stream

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

            try
            {

                if(outputDevice is not null)
                {
                    //StopAudio();
                    //outputDevice.Stop();
                    //firstDevice = new WaveOutEvent { DesiredLatency = 150 };
                    ////firstDevice.PlaybackStopped += OnPlaybackStopped;
                    //firstReader = new MediaFoundationReader(path);

                    //firstDevice.Init(audioFileReader);
                    //firstDevice.Volume = volume;
                    //firstDevice?.Play();

                    //DisposeDevices();

                    return;
                }



                firstDevice = new WaveOutEvent { DesiredLatency = 150 };
                firstReader = new MediaFoundationReader(path);
                firstDevice.Volume = volume;
                firstDevice.Init(firstReader);
                firstDevice?.Play();

                outputDevice = firstDevice;
                audioFileReader = firstReader;
                outputDevice.PlaybackStopped += OnPlaybackStopped;

                firstDevice = null;
                firstReader = null;
            }
            catch(Exception e)
            {
                // NAudio.MM.Exception: 'NoDriver calling waveOutRestart' NAudio.MmException: 'UnspecifiedError calling waveOutOpen'
                // System.Runtime.InteropServices.COMException: 'Typ strumienia bajtów podanego adresu URL jest nieobsługiwany. (0xC00D36C4)'
                // UnspecifiedError calling waveOutOpen
                
                DisposeDevices();
                //throw;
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

            if(outputDevice is not null)
                outputDevice.PlaybackStopped -= OnPlaybackStopped;

            outputDevice?.Dispose();
            audioFileReader?.Dispose();

            outputDevice = null;
            audioFileReader = null;

            //if (firstDevice is not null)
            //{
            //    outputDevice = firstDevice;
            //    audioFileReader = firstReader;
            //    outputDevice.PlaybackStopped += OnPlaybackStopped;

            //    firstDevice.Dispose();
            //    firstDevice = null;
            //    firstReader.Dispose();
            //    firstReader = null;
            //}
        }

        //private void DisposeDevices2()
        //{
        //    if (tempDevice is null && tempReader is null)
        //        return;

        //    tempDevice.PlaybackStopped -= OnPlaybackStopped;
        //    tempDevice?.Dispose();
        //    tempDevice = null;
        //    tempReader?.Dispose();
        //    tempReader = null;
        //}

        #endregion
    }
}
