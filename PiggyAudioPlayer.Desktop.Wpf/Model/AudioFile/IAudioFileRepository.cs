namespace PiggyAudioPlayer.Desktop.Wpf.Model.AudioFile
{
    public interface IAudioFileRepository
    {
        AudioFileMetadata GetAudioFileByPath(string path);
        Task<AudioFileMetadata> GetAudioFileByPathAsync(string path);
        Task<List<AudioFileMetadata>> GetAudioFilesByPathsAsync(IEnumerable<string> paths);
    }
}
