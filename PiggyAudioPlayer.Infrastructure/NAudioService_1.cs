using PiggyAudioPlayer.Core.Abstractions;

namespace PiggyAudioPlayer.Infrastructure
{
    public class NAudioServiceOld : IAudioPlayerService
    {
        #region PrivateFields

        private double _volume; // switching between engines requires volume caching
        private readonly Queue<NAudioEngineOld> _engines;
        private NAudioEngineOld _audioEngine => _engines.Peek();

        #endregion
        #region Properties

        public double Volume
        {
            get => _volume;
            set
            {
                _volume = value;
                _audioEngine.Volume = value;
            }
        }

        public double Position
        {
            get => _audioEngine.Position;
            set => _audioEngine.Position = value;
        }

        public TimeSpan? CurrentTime => _audioEngine?.CurrentTime;

        public TimeSpan? TotalTime => _audioEngine?.TotalTime;

        public event Action AudioEnded;

        #endregion

        public NAudioServiceOld()
        {
            _engines = new Queue<NAudioEngineOld>();
            var eng = new NAudioEngineOld();
            eng.AudioEnded += OnAudioEnded;
            _engines.Enqueue(eng);
        }

        public async Task LoadAudioAsync(string path)
        {
            try
            {
                if (_audioEngine.IsLoading)
                {
                    _audioEngine.CancelInit = true;
                    var last = _engines.Dequeue();
                    last.AudioEnded -= OnAudioEnded;

                    var engine = new NAudioEngineOld();
                    _engines.Enqueue(engine);
                    engine.AudioEnded += OnAudioEnded;
                }

                _audioEngine.CreateDevices(path);
                await _audioEngine.InitAsync(path);
            }
            catch (Exception)
            {
                // TO DO:
                // log error
                return;
            }
        }

        public void PlayAudio()
        {
            try
            {
                _audioEngine.Volume = _volume;
                _audioEngine.PlayAudio();
            }
            catch (Exception)
            {
                // TO DO:
                throw;
            }
            
        }

        public void PauseAudio()
        {
            _audioEngine.PauseAudio();
        }

        public void ResumeAudio()
        {
            _audioEngine.ResumeAudio();
        }

        public void StopAudio()
        {
            _audioEngine.StopAudio();
        }

        private void OnAudioEnded(object sender, EventArgs args)
        {
            AudioEnded?.Invoke();
        }

        public void LoadAudio(string path)
        {
            throw new NotImplementedException();
        }
    }
}
