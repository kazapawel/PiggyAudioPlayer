using TagLibSharpService.Models;

namespace TagLibSharpService
{
    public interface IAudioFileMetadataService
    {
        AudioFileMetadataServiceResponse GetAudioFileMetadata(string path);
        Task<AudioFileMetadataServiceResponse> GetAudioFileMetadataAsync(string path);
        Task<List<AudioFileMetadataServiceResponse>> GetMultipleAudioFilesMetadataAsync(IEnumerable<string> paths);
    }
}