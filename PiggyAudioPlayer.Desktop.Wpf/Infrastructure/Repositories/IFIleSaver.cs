namespace PiggyAudioPlayer.Desktop.Wpf.Infrastructure.Repositories
{
    public interface IFIleSaver
    {
        Task ExportToFileAsync(string path, IEnumerable<string> lines);
        Task<string[]> ImportFromFileAsync(string path);
    }
}
