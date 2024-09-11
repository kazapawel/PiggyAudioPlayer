using System.Windows.Forms.VisualStyles;

namespace PiggyAudioPlayer.Desktop.Wpf.Models.Domain
{
    public class Playlist
    {
        // later it should be: id (uniqe), name, items
        public string Path { get; set; } // this will be 'connection string' and file will be 'database'
        public IEnumerable<AudioFile> Items { get; set; }
    }
}