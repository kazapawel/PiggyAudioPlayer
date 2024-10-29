namespace PiggyAudioPlayer.Desktop.Wpf.Models.Domain
{
    public interface IAudioFileRepository
    {
        AudioFileMetadata GetAudioFileByPath(string path);
        AudioFileMetadata GetAudioFileByPathAsync(string path);
        IEnumerable<AudioFileMetadata> GetAudioFilesByPathsAsync(string path);
    }
}
