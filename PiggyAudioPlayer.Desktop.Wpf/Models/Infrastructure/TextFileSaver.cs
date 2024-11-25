using System.IO;

namespace PiggyAudioPlayer.Desktop.Wpf.Model.Infrastructure
{
    /// <summary>
    ///     Saves and loads content from textfile.
    /// </summary>
    public class TextFileSaver
    {
        public static void ExportToFile(string path, IEnumerable<string> lines) => File.WriteAllLinesAsync(path, lines);
        public static async Task<string[]> ImportFromFileAsync(string path) => File.Exists(path) ? await File.ReadAllLinesAsync(path) : []; // maybe throw exception
        //public static string[] ImportFromFile(string path) => File.Exists(path) ? File.ReadAllLines(path) : []; // maybe throw expection
    }
}
