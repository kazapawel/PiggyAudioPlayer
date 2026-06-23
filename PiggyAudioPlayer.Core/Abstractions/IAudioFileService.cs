using PiggyAudioPlayer.Core.Models;

namespace PiggyAudioPlayer.Core.Abstractions;
public interface IAudioFileService
{
    ServiceResult<AudioFileMetadata> GetAudioFileMetadata(string path);
    Task<ServiceResult<AudioFileMetadata>> GetAudioFileMetadataAsync(string path);
    
    List<AudioFileResult> GetAudioFiles(IEnumerable<string> paths);
}