using System.IO;

namespace PiggyAudioPlayer.Desktop.Wpf.Models.Application
{
    /// <summary>
    ///     Saves and loads playlist from textfile.
    /// </summary>
    public class TextFileSaver
    {
        public static void ExportToFile(string path, IEnumerable<string> lines) => File.WriteAllLines(path, lines);
        public static IEnumerable<string> ImportFromFile(string path) => File.Exists(path) ? File.ReadAllLines(path) : []; // maybe throw expection
        public static async Task<IEnumerable<string>> ImportFromFileAsync(string path) => File.Exists(path) ? await File.ReadAllLinesAsync(path) : []; // maybe throw exception
    }
}
