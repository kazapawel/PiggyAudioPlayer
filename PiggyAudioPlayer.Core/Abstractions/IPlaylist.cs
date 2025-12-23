using System.Collections.ObjectModel;

namespace PiggyAudioPlayer.Core.Abstractions
{
    public interface IPlaylist<T>
    {
        ObservableCollection<T> PlaylistItems { get; set; }
        bool IsBusy { get; set; }
    }
}
