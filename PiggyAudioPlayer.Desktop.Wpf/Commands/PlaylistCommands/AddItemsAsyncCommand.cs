using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Models.Domain;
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

            //var audioFiles  = await GetAudioFiles(_playlistViewModel.IncomingFilesPaths);
            var audioFiles  = await GetAudioFiles();
            
            foreach (var item in audioFiles)
                _playlistViewModel.PlaylistItems.Add(new PlaylistItemViewModel(item));

            _playlistViewModel.NotifyPropertyChanged(nameof(_playlistViewModel.PlaylistItems));
        }

        //private async Task<IEnumerable<AudioFileMetadata>> GetAudioFiles(IEnumerable<string> paths)
        //{
        //    var tracksCollection = new List<AudioFileMetadata>();

        //    foreach (var path in paths)
        //    {
        //        var item = await Task.Run(() => _playlistService.GetAudioFileByPath(path));
        //        tracksCollection.Add(item);
        //    }

        //    return tracksCollection;
        //}

        private async Task<IEnumerable<AudioFileMetadata>> GetAudioFiles()
        {
            var tracksCollection = new List<AudioFileMetadata>();

            foreach (var path in _playlistViewModel.IncomingFilesPaths)
            {
                var item = await Task.Run(() => _playlistService.GetAudioFileByPath(path));
                tracksCollection.Add(item);
            }

            return tracksCollection;
        }
    }
}
