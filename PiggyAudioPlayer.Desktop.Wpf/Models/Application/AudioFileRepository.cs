using PiggyAudioPlayer.Desktop.Wpf.Models.Domain;

namespace PiggyAudioPlayer.Desktop.Wpf.Models.Application
{
    public class AudioFileRepository : IAudioFileRepository
    {
        public AudioFile GetAudioFileByPath(string path)
        {
            // TO DO: if something is null replace data with other data lol
            return TagLibService.CreateAudioFile(0, path);
        }
    }
}
