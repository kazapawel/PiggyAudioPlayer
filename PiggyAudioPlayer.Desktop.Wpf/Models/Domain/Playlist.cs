using System.Windows.Forms.VisualStyles;

namespace PiggyAudioPlayer.Desktop.Wpf.Models.Domain
{
    public class Playlist
    {
        public string Path { get; set; }
        public IEnumerable<AudioFile> Items { get; set; }
    }
}