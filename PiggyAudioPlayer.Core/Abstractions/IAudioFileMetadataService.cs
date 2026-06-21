using PiggyAudioPlayer.Core.Models;

namespace PiggyAudioPlayer.Core.Abstractions;
public interface IAudioFileMetadataService
{
    ServiceResult<AudioFileMetadata> GetAudioFileMetadata(string path);
    Task<ServiceResult<AudioFileMetadata>> GetAudioFileMetadataAsync(string path);
    
    List<AudioFileResult> GetAudioFiles(IEnumerable<string> paths);
    Task<List<AudioFileResult>> GetAudioFilesAsync(IEnumerable<string> paths);
}