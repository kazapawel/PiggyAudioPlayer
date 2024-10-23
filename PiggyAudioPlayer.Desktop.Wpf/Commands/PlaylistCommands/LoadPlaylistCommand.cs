using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Models.Application;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands
{
    public class LoadPlaylistCommand : CommandBase
    {
        private readonly PlaylistViewModel _viewModel;
        private readonly PlaylistService _playlistService;

        public LoadPlaylistCommand(
            PlaylistViewModel viewModel, 
            PlaylistService playlistService
        )
        {
            _viewModel = viewModel;
            _playlistService = playlistService;
        }

        /// <summary>
        ///     It will be async method.
        /// </summary>
        public override void Execute(object parameter)
        {
            try
            {
                var playlist = _playlistService.GetPlaylistByPath("C:/first piggy playlist.txt"); // path from settings and default path

                foreach (var item in playlist.Items) // parameter or settings
                {
                    var audioFileItem = TagLibService.CreateAudioFile(item);
                    _viewModel.PlaylistItems.Add(new PlaylistItemViewModel(audioFileItem));
                }
            }
            catch (Exception e)
            {
                throw; // implement
            }
            
        }
    }
}
