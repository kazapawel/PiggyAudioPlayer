using PiggyAudioPlayer.Desktop.Wpf.Model.AudioFile;
using TagLibSharpService;

namespace PiggyAudioPlayer.Desktop.Wpf.Model.Infrastructure
{
    public class AudioFileRepository : IAudioFileRepository
    {
        public AudioFileDto GetAudioFileByPath(string path)
        {
            // TO DO: if something is null replace data with other data lol
            var metadata = TagLibSharpAudioFileService.GetAudioFileMetadata(path);
        }

        public async Task<AudioFileDto> GetAudioFileByPathAsync(string path)
        {
            return await TagLibSharpAudioFileService.CreateAudioFileAsync(path);
        }

        public async Task<List<AudioFileDto>> GetAudioFilesByPathsAsync(IEnumerable<string> paths)
        {
            return await TagLibSharpAudioFileService.CreateAudioFilesAsync(paths.ToArray());
        }
    }
}
