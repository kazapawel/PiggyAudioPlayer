namespace PiggyAudioPlayer.Desktop.Wpf.Models.Domain
{
    public interface IAudioFileRepository
    {
        AudioFileMetadata GetAudioFileByPath(string path);
        Task<AudioFileMetadata> GetAudioFileByPathAsync(string path);
        Task<List<AudioFileMetadata>> GetAudioFilesByPathsAsync(IEnumerable<string> paths);
    }
}
