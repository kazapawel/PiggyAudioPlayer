using System.IO;

namespace PiggyAudioPlayer.Desktop.Wpf.Infrastructure.Services
{
    /// <summary>
    ///     Saves and loads content from textfile.
    /// </summary>
    public class TextFileSaver
    {
        public static async Task ExportToFile(string path, IEnumerable<string> lines) => await File.WriteAllLinesAsync(path, lines);
        public static async Task<string[]> ImportFromFileAsync(string path) => File.Exists(path) ? await File.ReadAllLinesAsync(path) : []; // maybe throw exception
    }
}
