using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Infrastructure
{
    public class NAudioService : IAudioPlayerService
    {
        long flag = 1;
        private double _volume;
        private readonly Queue<NAudioEngine> _engines;
        private NAudioEngine _audioEngine => _engines.Peek();
        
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

        public NAudioService()
        {
            _engines = new Queue<NAudioEngine>();
            var engine = new NAudioEngine();
            flag++;
            engine.Id = flag;
            _engines.Enqueue(new NAudioEngine());
        }

        public async Task LoadAudioAsync(string path)
        {
            try
            {
                if (_engines.Any())
                {
                    if (_audioEngine.IsLoading)
                    {
                        _audioEngine.CancelInit = true;
                        _engines.Dequeue();
                        
                        var engine = new NAudioEngine();
                        flag++;
                        engine.Id = flag;
                        _engines.Enqueue(engine);
                    }
                }
                else
                {
                    var engine = new NAudioEngine();
                    flag++;
                    engine.Id = flag;
                    _engines.Enqueue(new NAudioEngine());
                }

                await _audioEngine.InitAsync(path);
                //var engine = new NAudioEngine();
                //flag++;
                //engine.Id = flag;
                //_engines.Enqueue(engine);
                
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void PlayAudio()
        {
            _audioEngine.Volume = _volume;
            _audioEngine.PlayAudio();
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
    }
}
