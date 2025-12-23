using System.Collections.ObjectModel;

namespace PiggyAudioPlayer.Core.Abstractions
{
    public interface IPlaylistItems<T>
    {
        ObservableCollection<T> PlaylistItems { get; set; }
    }
}
