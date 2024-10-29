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
            if (_playlistViewModel.IncomingFilesPaths is null || !_playlistViewModel.IncomingFilesPaths.Any())
                return;

            var newPlaylist  = await AddItems(_playlistViewModel.IncomingFilesPaths);
            
            foreach (var item in newPlaylist)
                _playlistViewModel.PlaylistItems.Add(item);

            _playlistViewModel.NotifyPropertyChanged(nameof(_playlistViewModel.PlaylistItems));
        }

        private async Task<List<PlaylistItemViewModel>> AddItems(IEnumerable<string> paths)
        {
            var tracksCollection = new List<PlaylistItemViewModel>();
            
            foreach (var path in paths)
            {
                var track = await Task.Run(() => _playlistService.GetAudioFileByPath(path));
                var item = new PlaylistItemViewModel(track);
                
                tracksCollection.Add(item);
            }

            return tracksCollection;
        }
    }
}
