using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Models.Application;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands
{
    public class LoadPlaylistAsyncCommand : CommandBaseAsync
    {
        private readonly PlaylistViewModel _playlistViewModel;
        private readonly PlaylistService _playlistService;

        public LoadPlaylistAsyncCommand(
            PlaylistViewModel viewModel, 
            PlaylistService playlistService
        )
        {
            _playlistViewModel = viewModel;
            _playlistService = playlistService;
        }

        /// <summary>
        ///     It will be async method.
        /// </summary>
        protected override async Task ExecuteAsync(object parameter)
        {
            try
            {
                var playlist = _playlistService.GetPlaylistByPath("C:/first piggy playlist.txt"); // path from settings and default path
                
                var audioFiles = await _playlistService.GetAudioFilesByPathsAsync(playlist.Items);

                foreach (var item in audioFiles)
                    _playlistViewModel.PlaylistItems.Add(new PlaylistItemViewModel(item));
            }
            catch (Exception e)
            {
                throw; // implement
            }
            
        }
    }
}
