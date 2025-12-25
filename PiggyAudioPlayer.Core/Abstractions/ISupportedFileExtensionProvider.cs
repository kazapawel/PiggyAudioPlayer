namespace PiggyAudioPlayer.Core.Abstractions
{
    public interface ISupportedFileExtensionProvider
    {
        string[] SupportedFileExtensions { get; };
    }
}
