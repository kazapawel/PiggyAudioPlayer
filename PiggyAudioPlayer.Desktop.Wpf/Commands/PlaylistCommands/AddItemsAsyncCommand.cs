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

            //var audioFiles  = await GetAudioFiles();
            var audioFiles = await GetAudioFiles2();
            
            foreach (var item in audioFiles)
                _playlistViewModel.PlaylistItems.Add(new PlaylistItemViewModel(item));
        }

        /// <summary>
        ///     Gets audio files metadata async.
        /// </summary>
        private async Task<IEnumerable<AudioFileMetadata>> GetAudioFiles()
        {
            var tracksCollection = new List<AudioFileMetadata>();

            foreach (var path in _playlistViewModel.IncomingFilesPaths)
            {
                var item = await _playlistService.GetAudioFileByPathAsync(path);
                tracksCollection.Add(item);
            }

            return tracksCollection;
        }

        /// <summary>
        ///     Gets audio files metadata async.
        /// </summary>
        private async Task<IEnumerable<AudioFileMetadata>> GetAudioFiles2()
        {
            var tracksCollection = await _playlistService.GetAudioFilesByPathsAsync(_playlistViewModel.IncomingFilesPaths);
            return tracksCollection;
        }
    }
}
