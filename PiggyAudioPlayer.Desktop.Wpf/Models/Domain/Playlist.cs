namespace PiggyAudioPlayer.Desktop.Wpf.Models.Domain
{
    public class Playlist
    {
        /// <summary>
        ///     Unique identifier.
        /// </summary>
        public long Id { get; set; }
        
        /// <summary>
        /// File path which holds the playlist.
        /// </summary>
        public string Path { get; set; } // this will be 'connection string' and file will be 'database'
        
        /// <summary>
        ///     Playlist's custom name
        /// </summary>
        public string Name { get; set; }
        
        /// <summary>
        ///     Collection of all playlist items which are essentialy files paths. 
        /// </summary>
        public IEnumerable<string> Items { get; set; }
    }
}