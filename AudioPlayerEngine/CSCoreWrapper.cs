//using CSCore.SoundOut;
//using CSCore;
//using CSCore.Codecs;
//using CSCore.CoreAudioAPI;

//namespace AudioPlayerEngine
//{
//    public class CSCoreWrapper : IAudioEngine
//    {
//        public int Volume
//        {
//            get
//            {
//                if (_soundOut != null)
//                    return Math.Min(100, Math.Max((int)(_soundOut.Volume * 100), 0));
//                return 100;
//            }
//            set
//            {
//                if (_soundOut != null)
//                {
//                    _soundOut.Volume = Math.Min(1.0f, Math.Max(value / 100f, 0f));
//                }
//            }
//        }

//        public event EventHandler AudioEnded;

//        private ISoundOut _soundOut;
//        private IWaveSource _waveSource;

//        public event EventHandler<PlaybackStoppedEventArgs> PlaybackStopped;
       
//        public TimeSpan GetAudioCurrentTime()
//        {
//            throw new NotImplementedException();
//        }

//        public long GetAudioLength()
//        {
//            return 0;
//            throw new NotImplementedException();
//        }

//        public long GetAudioPosition()
//        {
//            return 0;
//            throw new NotImplementedException();
//        }

//        public TimeSpan GetAudioTotalTime()
//        {
//            throw new NotImplementedException();
//        }

//        public void PauseAudio()
//        {
//            throw new NotImplementedException();
//        }

//        public void PlayAudio(string path, float volume)
//        {
//            var _devices = new List<MMDevice>();
//            using (var mmdeviceEnumerator = new MMDeviceEnumerator())
//            {
//                using (
//                    var mmdeviceCollection = mmdeviceEnumerator.EnumAudioEndpoints(DataFlow.Render, DeviceState.Active))
//                {
//                    foreach (var device in mmdeviceCollection)
//                    {
//                        _devices.Add(device);
//                    }
//                }
//            }


//            _waveSource =
//                CodecFactory.Instance.GetCodec(path)
//                        .ToSampleSource()
//                        .ToWaveSource();
//            Volume = 50;
//            _soundOut = new WasapiOut()
//            { Latency = 100, Device = _devices.First() };
                
//            _soundOut.Initialize(_waveSource);

//                if (PlaybackStopped != null) _soundOut.Stopped += PlaybackStopped;

//            _soundOut.Play();
//        }

//        public void ResumeAudio()
//        {
//            throw new NotImplementedException();
//        }

//        public void SetAudioPosition(long value)
//        {
//            throw new NotImplementedException();
//        }

//        public void SetAudioVolume(float volume)
//        {
//            throw new NotImplementedException();
//        }

//        public void StopAudio()
//        {
//            _soundOut?.Stop();

//            CleanupPlayback();
//        }

//        private void CleanupPlayback()
//        {
//            if (_soundOut != null)
//            {
//                _soundOut.Dispose();
//                _soundOut = null;
//            }
//            if (_waveSource != null)
//            {
//                _waveSource.Dispose();
//                _waveSource = null;
//            }
//        }
//    }
//}
