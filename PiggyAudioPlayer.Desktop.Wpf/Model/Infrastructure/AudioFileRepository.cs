using PiggyAudioPlayer.Desktop.Wpf.Model.AudioFile;

namespace PiggyAudioPlayer.Desktop.Wpf.Model.Infrastructure
{
    public class AudioFileRepository : IAudioFileRepository
    {
        public AudioFileMetadata GetAudioFileByPath(string path)
        {
            // TO DO: if something is null replace data with other data lol
            return TagLibService.CreateAudioFile(path);
        }

        public async Task<AudioFileMetadata> GetAudioFileByPathAsync(string path)
        {
            return await TagLibService.CreateAudioFileAsync(path);
        }

        public async Task<List<AudioFileMetadata>> GetAudioFilesByPathsAsync(IEnumerable<string> paths)
        {
            return await TagLibService.CreateAudioFilesAsync(paths.ToArray());
        }
    }
}
