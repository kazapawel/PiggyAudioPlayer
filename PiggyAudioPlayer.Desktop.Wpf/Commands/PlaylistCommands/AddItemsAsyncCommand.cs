using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands
{
    public class AddItemsAsyncCommand : CommandBaseAsync
    {
        private readonly PlaylistViewModel _playlistViewModel;
        private readonly PlaylistService _playlistService;

        public AddItemsAsyncCommand(
            PlaylistViewModel playlistViewModel, 
            PlaylistService playlistService
        )
        {
            _playlistViewModel = playlistViewModel;
            _playlistService = playlistService;
        }

        protected override async Task ExecuteAsync(object parameter)
        {
            // TO DO: try catch
            if (_playlistViewModel.IncomingFilesPaths is null || !_playlistViewModel.IncomingFilesPaths.Any())
                return;

            var audioFiles  = await _playlistService.GetAudioFilesByPathsAsync(_playlistViewModel.IncomingFilesPaths);

            foreach (var item in audioFiles)
                _playlistViewModel.PlaylistItems.Add(new PlaylistItemViewModel(item));
        }
    }
}
