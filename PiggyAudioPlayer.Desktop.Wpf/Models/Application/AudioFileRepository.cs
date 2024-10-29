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

        public Task<AudioFileMetadata> GetAudioFileByPathAsync(string path)
        {
            return TagLibService.CreateAudioFileAsync(path);
        }

        public IEnumerable<AudioFileMetadata> GetAudioFilesByPathsAsync(IEnumerable<string> paths)
        {
            throw new NotImplementedException();
        }
    }
}
