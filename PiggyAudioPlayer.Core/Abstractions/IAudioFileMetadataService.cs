using PiggyAudioPlayer.Core.Models;

namespace PiggyAudioPlayer.Core.Abstractions;
public interface IAudioFileMetadataService
{
    Task<AudioFileMetadata> GetAudioFileMetadataAsync(string path);
    Task<List<AudioFileMetadata>> GetAudioFilesMetadataByPathsAsync(IEnumerable<string> paths);
}