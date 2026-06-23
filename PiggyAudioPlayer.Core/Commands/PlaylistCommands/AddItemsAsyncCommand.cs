using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;
using static PiggyAudioPlayer.Core.Models.AudioFileResult;

namespace PiggyAudioPlayer.Core.Commands.PlaylistCommands
{
    public class AddItemsAsyncCommand : CommandBaseAsync
    {
        private readonly IPlaylist<PlaylistItemViewModel> _playlistViewModel;
        private readonly IAudioFileService _metadataService;

        public AddItemsAsyncCommand(
            IPlaylist<PlaylistItemViewModel> playlistViewModel,
            IAudioFileService metadataService
        )
        {
            _playlistViewModel = playlistViewModel;
            _metadataService = metadataService;
        }

        public override async Task ExecuteAsync(object parameter)
        {
            if (parameter is not IEnumerable<string> paths)
            {
                return;
            }

            try
            {
                _playlistViewModel.IsBusy = true;

                var results = await Task.Run(() => _metadataService.GetAudioFiles(paths));

                foreach (var item in results)
                {
                    if (item.IsSuccess)
                    {
                        _playlistViewModel.PlaylistItems.Add(new PlaylistItemViewModel(item.Data));
                    }
                    else
                    {
                        // move this to mapper and remove mapping from PlaylistItemViewModel
                        var playlistItem = item.FailureContext.Reason switch
                        {
                            AudioFileMetadataFailureReason.NoMetadata => new PlaylistItemViewModel(item.Data),
                            _ => new PlaylistItemViewModel(item.Data, item.FailureContext.Error),
                            // AudioFileMetadataFailureReason.FileTypeNotSupported
                            // AudioFileMetadataFailureReason.FileTypeNotSupported => new PlaylistItemViewModel(item.Data, item.FailureContext.Error),
                        };
                        
                        _playlistViewModel.PlaylistItems.Add(playlistItem);
                    }
                }
            }
            catch (Exception e)
            {
                // TO DO : error service
            }
            finally
            {
                _playlistViewModel.IsBusy = false;
            }

        }
    }
}
