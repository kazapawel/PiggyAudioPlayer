namespace PiggyAudioPlayer.Desktop.Wpf.Models.Domain
{
    public interface IAudioFileRepository
    {
        AudioFileMetadata GetAudioFileByPath(string path);
    }
}
