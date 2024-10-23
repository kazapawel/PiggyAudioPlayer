namespace PiggyAudioPlayer.Desktop.Wpf.Models.Domain
{
    public class Playlist
    {
        // later it should be: id (uniqe), name, items
        public string Path { get; set; } // this will be 'connection string' and file will be 'database'
        public string Name { get; set; }
        //public IEnumerable<AudioFile> Items { get; set; }
        public IEnumerable<string> Items { get; set; }
    }
}