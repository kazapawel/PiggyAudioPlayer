using PiggyAudioPlayer.Desktop.Wpf.Models.AudioFileMetadata;

namespace PiggyAudioPlayer.Desktop.Wpf.Infrastructure.Repositories
{
    public class AudioFileMetadataRepository : IAudioFileMetadataRepository
    {
        public Task<AudioFileMetadata> GetAudioFileMetadataAsync(string path)
        {
            throw new NotImplementedException();
        }

        public Task<List<AudioFileMetadata>> GetAudioFilesMetadataByPathsAsync(IEnumerable<string> paths)
        {
            throw new NotImplementedException();
        }
    }
}
