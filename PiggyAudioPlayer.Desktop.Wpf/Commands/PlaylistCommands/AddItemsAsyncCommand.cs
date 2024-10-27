using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;
using System.Collections.ObjectModel;
using TagLib.Mpeg;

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

            _playlistViewModel.PlaylistItems = await Task.Run(() => AddItems());
            _playlistViewModel.NotifyPropertyChanged(nameof(_playlistViewModel.PlaylistItems));
        }

        private ObservableCollection<PlaylistItemViewModel> AddItems()
        {
            var tracksCollection = new ObservableCollection<PlaylistItemViewModel>();

            //Adds present items to new collection
            foreach (var item in _playlistViewModel.PlaylistItems)
            {
                tracksCollection.Add(item);
            }

            // creates and adds new items
            foreach (var path in _playlistViewModel.IncomingFilesPaths)
            {
                var track = _playlistService.GetAudioFileByPath(path);
                var item = new PlaylistItemViewModel(track);
                tracksCollection.Add(item);
            }

            return tracksCollection;
        }
    }
}
