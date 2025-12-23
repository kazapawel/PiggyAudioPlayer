using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;

namespace PiggyAudioPlayer.Core.Commands.PlaylistCommands
{
    public class ClearPlaylistCommand : CommandBase
    {
        private readonly IPlaylistItems<PlaylistItemViewModel> _playlist;

        public ClearPlaylistCommand(IPlaylistItems<PlaylistItemViewModel> playlist)
        {
            _playlist = playlist;
        }

        public override void Execute(object parameter)
        {
            _playlist.PlaylistItems.Clear();
        }
    }
}
