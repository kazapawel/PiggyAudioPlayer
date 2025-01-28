using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Infrastructure
{
    public class NAudioService : IAudioPlayerService
    {
        #region PrivateFields

        private double _volume; // switching between engines requires volume caching
        private readonly Queue<NAudioEngine> _engines;
        private NAudioEngine _audioEngine => _engines.Peek();
        private NAudioEngine _temp;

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

        public TimeSpan CurrentTime => _audioEngine.CurrentTime;

        public TimeSpan TotalTime => _audioEngine.TotalTime;

        public event EventHandler AudioEnded;

        #endregion

        public NAudioService()
        {
            _engines = new Queue<NAudioEngine>();
            var eng = new NAudioEngine();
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

                    var engine = new NAudioEngine();
                    _engines.Enqueue(engine);
                    engine.AudioEnded += OnAudioEnded;
                }

                _audioEngine.CreateDevices(path);
                await _audioEngine.InitAsync(path);
                
                //await Task.Run(() => _audioEngine.Init(path));
            }
            catch (Exception)
            {
                // TO DO:
                throw;
            }
        }

        public void PlayAudio()
        {
            try
            {
                _audioEngine.Volume = _volume;
                _audioEngine.PlayAudio();
            }
            catch (Exception e)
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
            AudioEnded?.Invoke(this, null);
        }
    }
}
