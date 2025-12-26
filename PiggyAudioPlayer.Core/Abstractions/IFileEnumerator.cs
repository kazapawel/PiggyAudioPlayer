namespace PiggyAudioPlayer.Core.Abstractions
{
    public interface IFileEnumerator
    {
        public string[] GetAllFilesPaths(IEnumerable<string> paths);
    }
}
