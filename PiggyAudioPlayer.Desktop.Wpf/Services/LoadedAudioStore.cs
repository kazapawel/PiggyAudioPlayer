using System.IO;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class LoadedAudioStore
    {
        private string audioPath;

        public event Action<string> AudioLoaded;

        public void LoadAudio(string path)
        {
            audioPath = path;
            AudioLoaded?.Invoke(path);
        }

        public string GetAudio()
        {
            return audioPath;
        }
    }
}
