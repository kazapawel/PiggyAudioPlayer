using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands
{
    public class AddFilesAsyncCommand : CommandBaseAsync
    {
        private readonly PlaylistViewModel _viewModel;

        public AddFilesAsyncCommand(PlaylistViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        protected override async Task ExecuteAsync(object parameter)
        {
            //await playlistVM.AddTracksToPlaylistAsync(playlistVM.IncomingFiles);
        }
    }
}
