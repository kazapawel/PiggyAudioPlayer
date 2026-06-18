using PiggyAudioPlayer.Core.Models;

namespace PiggyAudioPlayer.Core.Abstractions;
public interface IAudioFileMetadataService
{
    ServiceResult<AudioFileMetadata> GetAudioFileMetadata(string path);
    Task<ServiceResult<AudioFileMetadata>> GetAudioFileMetadataAsync(string path);
    List<ServiceResult<AudioFileMetadata>> GetAudioFilesMetadata(IEnumerable<string> paths);
    Task<List<ServiceResult<AudioFileMetadata>>> GetAudioFilesMetadataAsync(IEnumerable<string> paths);
}