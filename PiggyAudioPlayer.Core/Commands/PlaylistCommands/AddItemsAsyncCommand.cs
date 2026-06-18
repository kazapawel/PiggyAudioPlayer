using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Core.Commands.PlaylistCommands
{
    public class AddItemsAsyncCommand : CommandBaseAsync
    {
        private readonly IPlaylist<PlaylistItemViewModel> _playlistViewModel;
        private readonly IAudioFileMetadataService _metadataService;
        private readonly IFileEnumerator _fileEnumerator;

        public AddItemsAsyncCommand(
            IPlaylist<PlaylistItemViewModel> playlistViewModel,
            IAudioFileMetadataService metadataService,
            IFileEnumerator fileEnumerator
        )
        {
            _playlistViewModel = playlistViewModel;
            _metadataService = metadataService;
            _fileEnumerator = fileEnumerator;
        }

        public override async Task ExecuteAsync(object parameter)
        {
            if (parameter is not IEnumerable<string> paths) 
                return;

            try
            {
                _playlistViewModel.IsBusy = true;

                var supportedFiles = await _fileEnumerator.GetSupportedFilesAsync(paths);
                
                if (supportedFiles is null || supportedFiles.Length == 0)
                    return;

                //var results = _metadataService.GetAudioFilesMetadata(supportedFiles);
                var results = await Task.Run(() => _metadataService.GetAudioFilesMetadata(supportedFiles));

                //var results = await _metadataService.GetAudioFilesMetadataAsync(supportedFiles);

                foreach (var item in results)
                {
                    var itemViewModel = item.IsSuccess
                        ? new PlaylistItemViewModel(item.Data)
                        : new PlaylistItemViewModel(
                            path: item.Data.Path
                        );

                    _playlistViewModel.PlaylistItems.Add(itemViewModel);
                }

                // TO DO: test in future how adding files one by one works
                //Dispatcher.Invoke(() =>
                //      _playlistViewModel.PlaylistItems.Add(...)
            }
            catch (Exception e)
            {
                // TO DO : error service
                //throw;
            }
            finally
            {
                _playlistViewModel.IsBusy = false;
            }

        }
    }
}
