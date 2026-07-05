namespace PiggyAudioPlayer.Core.Models
{
    public record AudioFile(string Path, string? FileName = default, AudioFileMetadata? Metadata = default);
}
