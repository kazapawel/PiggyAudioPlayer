namespace PiggyAudioPlayer.Desktop.Wpf.Models.Domain
{
    public interface IAudioFileRepository
    {
        AudioFile GetAudioFileByPath(string path);
    }
}
