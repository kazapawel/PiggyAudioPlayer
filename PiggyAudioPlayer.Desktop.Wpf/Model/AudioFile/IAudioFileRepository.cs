namespace PiggyAudioPlayer.Desktop.Wpf.Model.AudioFile
{
    public interface IAudioFileRepository
    {
        AudioFileDto GetAudioFileByPath(string path);
        Task<AudioFileDto> GetAudioFileByPathAsync(string path);
        Task<List<AudioFileDto>> GetAudioFilesByPathsAsync(IEnumerable<string> paths);
    }
}
