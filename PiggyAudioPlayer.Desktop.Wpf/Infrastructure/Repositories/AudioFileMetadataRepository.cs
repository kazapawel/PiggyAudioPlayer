using PiggyAudioPlayer.Desktop.Wpf.Models.AudioFileMetadata;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class AudioFileMetadataRepository : IAudioFileMetadataRepository
    {
        public Task<AudioFileMetadata> GetAudioFileMetadataAsync(string path)
        {
            throw new NotImplementedException();
        }
    }
}
