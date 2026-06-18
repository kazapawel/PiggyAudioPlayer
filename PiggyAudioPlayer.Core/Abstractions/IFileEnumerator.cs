namespace PiggyAudioPlayer.Core.Abstractions
{
    public interface IFileEnumerator
    {
        Task<string[]> GetSupportedFilesAsync(IEnumerable<string> paths);
    }
}
