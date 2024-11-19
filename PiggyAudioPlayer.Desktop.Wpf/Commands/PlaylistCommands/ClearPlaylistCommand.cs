using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands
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
