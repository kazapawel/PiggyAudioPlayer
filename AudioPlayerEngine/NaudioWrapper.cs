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


        private WaveOutEvent? tempDevice;
        private MediaFoundationReader? tempReader; // wave stream

        #endregion
        #region PublicProperties

        /// <summary>
        ///     Triggered when audio stream reaches and end.
        /// </summary>
        public event EventHandler AudioEnded;

        #endregion

        public NAudioWrapper()
        {
            //outputDevice = new WaveOutEvent();
            //mixer = new MixingSampleProvider(WaveFormat.CreateIeeeFloatWaveFormat(44100, 2));
            //mixer.ReadFully = true;
            //outputDevice.Init(mixer);
            //outputDevice.Play();
        }

        #region PublicMethods

        /// <summary>
        ///     Plays audio located under audio path.
        /// </summary>
        /// <exception cref="AudioPathNotSetException"></exception>
        public void PlayAudio(string path, float volume)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new AudioPathNotSetException();



            //if (outputDevice is not null || audioFileReader is not null)
            //{
            //    //outputDevice.Init(audioFileReader);
            //    //outputDevice.Play();
            //    return;
            //}

            // already playing
            //if (outputDevice is not null)
            //{
            //    tempDevice = new WaveOutEvent { DesiredLatency = 150 };
            //    tempReader = new MediaFoundationReader(path);
            //    tempDevice.Init(tempReader);
            //    tempDevice?.Play();

            //    outputDevice?.Stop();
            //    outputDevice.PlaybackStopped -= OnPlaybackStopped;
            //    outputDevice?.Dispose();
            //    outputDevice = null;
            //    audioFileReader?.Dispose();
            //    audioFileReader = null;

            //    outputDevice = tempDevice;
            //    audioFileReader = tempReader;
            //    //outputDevice.PlaybackStopped += OnPlaybackStopped;

            //    return;
            //}

            try
            {
                //if (tempDevice is not null || tempReader is not null)
                //{
                //    //outputDevice2?.Stop();
                //    tempDevice.PlaybackStopped -= OnPlaybackStopped;
                //    tempDevice?.Dispose();
                //    tempDevice = null;
                //    tempReader?.Dispose();
                //    tempReader = null;
                //}

                if(outputDevice is not null)
                {
                    outputDevice.Stop();
                }

                // creates device
                if(firstDevice is null)
                {
                    firstDevice = new WaveOutEvent { DesiredLatency = 150 };
                    firstDevice.PlaybackStopped += OnPlaybackStopped;
                }

                // creates file reader
                firstReader = new MediaFoundationReader(path);
                //var device = new MixingSampleProvider(firstReader);

                //var reader = new Mp3FileReader(path); outputDevice.Init(reader); outputDevice.Play();
                // NAudio.MM.Exception: 'NoDriver calling waveOutRestart' NAudio.MmException: 'UnspecifiedError calling waveOutOpen'
                // System.Runtime.InteropServices.COMException: 'Typ strumienia bajtów podanego adresu URL jest nieobsługiwany. (0xC00D36C4)'
                // UnspecifiedError calling waveOutOpen

                firstDevice.Init(firstReader);
                firstDevice.Volume = volume;
                outputDevice = firstDevice;
                audioFileReader = firstReader;
                firstDevice = null;
                firstDevice = null;
                outputDevice?.Play();

            }
            catch(Exception e)
            {
                DisposeDevices();
                //throw;
            }
        }

        public async Task PlayAudioAsync(string path, float volume)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new AudioPathNotSetException();

            try
            {
                //if (tempDevice is not null || tempReader is not null)
                //{
                //    //outputDevice2?.Stop();
                //    tempDevice.PlaybackStopped -= OnPlaybackStopped;
                //    tempDevice?.Dispose();
                //    tempDevice = null;
                //    tempReader?.Dispose();
                //    tempReader = null;
                //}

                //if (outputDevice is not null)
                //{
                //    outputDevice.Stop();
                //    DisposeDevices();
                //}

                // creates device
                firstDevice = new WaveOutEvent { DesiredLatency = 150 };
                firstDevice.PlaybackStopped += OnPlaybackStopped;

                // creates file reader
                firstReader = new MediaFoundationReader(path);

                // NAudio.MM.Exception: 'NoDriver calling waveOutRestart' NAudio.MmException: 'UnspecifiedError calling waveOutOpen'
                // System.Runtime.InteropServices.COMException: 'Typ strumienia bajtów podanego adresu URL jest nieobsługiwany. (0xC00D36C4)'
                // UnspecifiedError calling waveOutOpen

                firstDevice.Init(firstReader);
                firstDevice.Volume = volume;
                await Task.Run(() => firstDevice?.Play());
                outputDevice = firstDevice;
                audioFileReader = firstReader;

                firstDevice = null;
                firstDevice = null;
            }
            catch (Exception e)
            {
                DisposeDevices();
                throw;
            }
        }

        private async Task InitDevives()
        {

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

            outputDevice.PlaybackStopped -= OnPlaybackStopped;

            outputDevice?.Dispose();
            audioFileReader?.Dispose();

            outputDevice = null;
            audioFileReader = null;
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
