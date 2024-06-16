using NAudio.Wave;

namespace AudioPlayerEngine
{
    public class AudioPlayer
    {
        private WaveOutEvent outputDevice;
        private MediaFoundationReader audioFile;

        public void PlayAudio()
        {
            // for test here
            if (outputDevice?.PlaybackState == PlaybackState.Playing)
            {
                outputDevice.Pause();
                return;
            }

            // NAudio.MM.Exception: 'NoDriver calling waveOutRestart'
            // if audio is paused resumes audio 
            if (outputDevice?.PlaybackState == PlaybackState.Paused)
                outputDevice.Play();
            else
            {
                outputDevice = new WaveOutEvent();
                outputDevice.PlaybackStopped += OnPlaybackStopped;

                try
                {
                    audioFile = new MediaFoundationReader("C:/mos.mp3");
                    //System.Runtime.InteropServices.COMException: 'Typ strumienia bajtów podanego adresu URL jest nieobsługiwany. (0xC00D36C4)'
                }
                catch (Exception e)
                {
                    DisposeDevices();
                    return;
                }

                outputDevice.Init(audioFile);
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
            audioFile?.Dispose();
            audioFile = null;
        }
    }
}
