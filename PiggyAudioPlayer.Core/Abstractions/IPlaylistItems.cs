using System.Collections.ObjectModel;

namespace PiggyAudioPlayer.Core.Abstractions
{
    public interface IPlaylistItems<T>
    {
        Collection<T> PlaylistItems { get; set; }
    }
}
