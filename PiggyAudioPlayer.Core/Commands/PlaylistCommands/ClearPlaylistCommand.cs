using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Core.Commands.PlaylistCommands
{
    public class ClearPlaylistCommand : CommandBase
    {
        private readonly IPlaylist<PlaylistItemViewModel> _playlist;

        public ClearPlaylistCommand(IPlaylist<PlaylistItemViewModel> playlist)
        {
            _playlist = playlist;
        }

        public override void Execute(object parameter = default)
        {
            _playlist.PlaylistItems.Clear();
        }
    }
}
