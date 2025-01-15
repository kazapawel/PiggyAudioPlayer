using NAudio.Wave;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Infrastructure
{
    public class NAudioService : IAudioPlayerService
    {
        private readonly Queue<NAudioEngine> _engines = new Queue<NAudioEngine>();
        private NAudioEngine _audioEngine => _engines.First();
        
        public double Volume
        {
            get => _audioEngine.Volume;
            set => _audioEngine.Volume = value;
        }
        public double Position
        {
            get => _audioEngine.Position;
            set => _audioEngine.Position = value;
        }

        public TimeSpan CurrentTime => _audioEngine.CurrentTime;

        public TimeSpan TotalTime => _audioEngine.TotalTime;

        public event EventHandler AudioEnded;

        public Task LoadAudioAsync(string path)
        {
            try
            {
                
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void PlayAudio()
        {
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
