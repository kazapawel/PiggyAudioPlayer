namespace PiggyAudioPlayer.Desktop.Wpf.Models
{
    /// <summary>
    /// Geting playlist items data (path and id) from file.
    /// 
    /// it should be:
    /// 
    /// PlaylistRepository
    ///     GetAllPlaylists()
    ///     SaveAllPlaylists();
    ///     GetPlaylistById()
    ///     etc.
    /// 
    /// </summary>
    public class AudioFileRepository
    {
        public Dictionary<int, string> GetAll()
        {
            var dict = new Dictionary<int, string>
            {
                {1, "C:/mos.mp3" },
                {2,"C:/Do De Te.mp3" },
                {3,"C:/Blu Mar Ten.mp3" },
                {4,"" },
            };

            return dict;
        }

        public void SaveAll(Dictionary<int, string> tracks)
        {
            throw new NotImplementedException();
        }
    }
}
