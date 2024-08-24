using System.IO;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class LoadedAudioService
    {
        public string AudioPath { get; set; } // TO DO: maybe this should be path provider service

        public event Action<string> AudioLoaded;

        public void LoadAudio(string path)
        {
            AudioPath = path;
            AudioLoaded?.Invoke(path);
        }
    }
}
