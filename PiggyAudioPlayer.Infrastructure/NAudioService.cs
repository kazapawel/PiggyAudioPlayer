using PiggyAudioPlayer.Core.Abstractions;

namespace PiggyAudioPlayer.Infrastructure
{
    public class NAudioService : IAudioPlayerService
    {
        #region PrivateFields

        private readonly NAudioEngine _audioEngine = new();
        private double _volume; // switching between engines requires volume caching
        private readonly SemaphoreSlim _semaphoreSlim = new(1, 1);
        private int _version;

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

        public async Task LoadAudioAsync(string path)
        {
            //var version = Interlocked.Increment(ref _version);

            //await _semaphoreSlim.WaitAsync();
            //try
            //{
            //    if (_version != version)
            //        return;

            //    await Task.Run(() => LoadAudio(path));
            //}
            //finally
            //{
            //    _semaphoreSlim.Release();
            //}

            await Task.Run(() => LoadAudio(path));
        }

        public void LoadAudio(string path)
        {
            _audioEngine.Init(path);
            _audioEngine.Volume = _volume;
        }

        public void PlayAudio()
        {
            try
            {
                _audioEngine.PlayAudio();
            }
            catch (Exception e)
            {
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
    }
}
