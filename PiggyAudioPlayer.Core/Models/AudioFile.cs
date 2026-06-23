namespace PiggyAudioPlayer.Core.Models
{
    public record AudioFile(string Path, string? FileName = default, AudioFileMetadata? Metadata = default);
    //{
    //    /// <summary>
    //    ///     Audio file's full path.
    //    /// </summary>
    //    public string Path { get; init; }

    //    /// <summary>
    //    ///     Audio file's name ex: audiofile.wav
    //    /// </summary>
    //    public string FileName { get; init; }

    //    /// <summary>
    //    ///     Audio files's available metadata.
    //    /// </summary>
    //    public AudioFileMetadata? Metadata {get; init;}
    //}
}
