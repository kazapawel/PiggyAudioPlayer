using PiggyAudioPlayer.Core.Abstractions;

namespace PiggyAudioPlayer.Infrastructure
{
    public class NAudioService : IAudioPlayerService
    {
        #region PrivateFields

        private readonly NAudioEngine _audioEngine;
        private double _volume;

        public NAudioService()
        {
            _audioEngine = new();
            _audioEngine.AudioEnded += OnAudioEnded;
        }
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

        public async Task<bool> LoadAudioAsync(string path)
        {
            var result = true;
            
            await Task.Run(() =>
            {
                try
                {
                    _audioEngine.Init(path);
                    _audioEngine.Volume = _volume;
                }
                catch (Exception e)
                {
                    // TO DO: proper result type
                    //"The byte stream type of the given URL is unsupported. (0xC00D36C4)"
                    result = false;
                    _audioEngine.DisposeDevices();
                }
            });

            return result;
        }

        public void PlayAudio()
        {
            try
            {
                _audioEngine.PlayAudio();
            }
            catch (Exception e)
            {
                // this is a hack to prevent "Must call Init first"
                // fix in future with multiple engines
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
