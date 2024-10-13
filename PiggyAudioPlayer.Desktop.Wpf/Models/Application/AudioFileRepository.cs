using PiggyAudioPlayer.Desktop.Wpf.Models.Domain;

namespace PiggyAudioPlayer.Desktop.Wpf.Models.Application
{
    public class AudioFileRepository : IAudioFileRepository
    {
        public AudioFile GetAudioFileByPath(string path)
        {
            return TagLibService.CreateAudioFile(0, path);
        }
    }
}
