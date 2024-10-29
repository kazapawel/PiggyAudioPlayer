using PiggyAudioPlayer.Desktop.Wpf.Models.Domain;

namespace PiggyAudioPlayer.Desktop.Wpf.Models.Application
{
    public class AudioFileRepository : IAudioFileRepository
    {
        public AudioFileMetadata GetAudioFileByPath(string path)
        {
            // TO DO: if something is null replace data with other data lol
            return TagLibService.CreateAudioFile(path);
        }

        public AudioFileMetadata GetAudioFileByPathAsync(string path)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<AudioFileMetadata> GetAudioFilesByPathsAsync(string path)
        {
            throw new NotImplementedException();
        }
    }
}
