using NAudio.Wave;

namespace AudioPlayerEngine
{
    public class AudioPlayer
    {
        private WaveOutEvent outputDevice;
        private AudioFileReader audioFile;

        public void PlayAudio()
        {
            if (outputDevice is null)
            {
                outputDevice = new WaveOutEvent();
                outputDevice.PlaybackStopped += OnPlaybackStopped;
            }
            audioFile = new AudioFileReader("C:/Mos.mp3");
            var t = new MediaFoundationReader("C:/Mos.mp3");
            outputDevice.Init(t);
            outputDevice.Play();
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
