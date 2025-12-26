namespace PiggyAudioPlayer.Core.Abstractions
{
    public interface IFileEnumerator
    {
        string[] GetAllFilesPaths(IEnumerable<string> paths);
        IEnumerable<string> EnumerateFiles(IEnumerable<string> paths);
    }
}
