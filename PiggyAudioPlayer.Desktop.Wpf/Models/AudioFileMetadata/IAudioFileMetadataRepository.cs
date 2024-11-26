namespace PiggyAudioPlayer.Desktop.Wpf.Models.AudioFileMetadata;
public interface IAudioFileMetadataRepository
{
    Task<AudioFileMetadata> GetAudioFileMetadataAsync(string path);
    Task<List<AudioFileMetadata>> GetAudioFilesMetadataByPathsAsync(IEnumerable<string> paths);
}