using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;

namespace PiggyAudioPlayer.Core.Commands.PlaylistCommands
{
    public class ClearPlaylistCommand : CommandBase
    {
        private readonly PlaylistViewModel _viewModel;

        public ClearPlaylistCommand(PlaylistViewModel playlistViewModel)
        {
            _viewModel = playlistViewModel;
        }

        public override void Execute(object parameter)
        {
            _viewModel.PlaylistItems.Clear();
        }
    }
}
