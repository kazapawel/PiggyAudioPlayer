using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AudioPlayerEngine
{
    public class CSCoreWrapper : IAudioEngine
    {
        public event EventHandler AudioEnded;

        public TimeSpan GetAudioCurrentTime()
        {
            throw new NotImplementedException();
        }

        public long GetAudioLength()
        {
            throw new NotImplementedException();
        }

        public long GetAudioPosition()
        {
            throw new NotImplementedException();
        }

        public TimeSpan GetAudioTotalTime()
        {
            throw new NotImplementedException();
        }

        public void PauseAudio()
        {
            throw new NotImplementedException();
        }

        public void PlayAudio(string path, float volume)
        {
            throw new NotImplementedException();
        }

        public void ResumeAudio()
        {
            throw new NotImplementedException();
        }

        public void SetAudioPosition(long value)
        {
            throw new NotImplementedException();
        }

        public void SetAudioVolume(float volume)
        {
            throw new NotImplementedException();
        }

        public void StopAudio()
        {
            throw new NotImplementedException();
        }
    }
}
