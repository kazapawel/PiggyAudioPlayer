using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;
using static PiggyAudioPlayer.Core.Models.AudioFileResult;

namespace PiggyAudioPlayer.Core.Commands.PlaylistCommands
{
    public class AddItemsCommandAsync : CommandBaseAsync
    {
        private readonly IPlaylist<PlaylistItemViewModel> _playlistViewModel;
        private readonly IAudioFileService _audioFileService;

        public AddItemsCommandAsync(
            IPlaylist<PlaylistItemViewModel> playlistViewModel,
            IAudioFileService audioFileService
        )
        {
            _playlistViewModel = playlistViewModel;
            _audioFileService = audioFileService;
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

                var results = await Task.Run(() => _audioFileService.GetAudioFiles(paths));

                foreach (var item in results)
                {
                    if (item.IsSuccess)
                    {
                        _playlistViewModel.PlaylistItems.Add(new PlaylistItemViewModel(item.Data));
                    }
                    else
                    {
                        if (item.FailureContext.Reason != AudioFileMetadataFailureReason.FileTypeNotSupported)
                        {
                            _playlistViewModel.PlaylistItems.Add(new PlaylistItemViewModel(
                                item.Data,
                                isCorrupted: true,
                                item.FailureContext.Error
                            ));
                        }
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
