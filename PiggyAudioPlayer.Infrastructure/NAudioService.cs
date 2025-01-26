using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Infrastructure
{
    public class NAudioService : IAudioPlayerService
    {
        private double _volume; // swtiching between engines requires volume caching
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
            _engines.Enqueue(new NAudioEngine());
        }

        public async Task LoadAudioAsync(string path)
        {
            try
            {
                if (_audioEngine.IsLoading)
                {
                    _audioEngine.CancelInit = true;
                    _engines.Dequeue();

                    var engine = new NAudioEngine();
                    _engines.Enqueue(engine);
                }

                await Task.Run(() => _audioEngine.Init(path));
            }
            catch (Exception)
            {
                throw;
            }
        }

        //public async Task LoadAudioAsync(string path)
        //{
        //    try
        //    {
        //        if (_audioEngine.IsLoading)
        //        {
        //            _audioEngine.CancelInit = true;
        //            _engines.Dequeue();

        //            var engine = new NAudioEngine();
        //            _engines.Enqueue(engine);
        //        }

        //        await _audioEngine.InitAsync(path);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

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
