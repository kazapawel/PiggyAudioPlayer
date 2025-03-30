using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.Models.AudioFileMetadata;
using PiggyAudioPlayer.Core.ViewModels;

namespace PiggyAudioPlayer.Core.Commands.PlaylistCommands
{
    public class AddItemsAsyncCommand : CommandBaseAsync
    {
        private readonly PlaylistViewModel _playlistViewModel;
        private readonly IAudioFileMetadataRepository _metadataRepository;

        public AddItemsAsyncCommand(
            PlaylistViewModel playlistViewModel,
            IAudioFileMetadataRepository metadataRepository
        )
        {
            _playlistViewModel = playlistViewModel;
            _metadataRepository = metadataRepository;
        }

        protected override async Task ExecuteAsync(object parameter)
        {
            try
            {
                _playlistViewModel.IsBusy = true;

                if (_playlistViewModel.IncomingFilesPaths is null || !_playlistViewModel.IncomingFilesPaths.Any())
                    return;

                var audioFiles = await _metadataRepository.GetAudioFilesMetadataByPathsAsync(_playlistViewModel.IncomingFilesPaths);

                foreach (var item in audioFiles)
                    _playlistViewModel.PlaylistItems.Add(new PlaylistItemViewModel(item));
            }
            catch (Exception)
            {
                // TO DO: error service
                throw;
            }
            finally
            {
                _playlistViewModel.IsBusy = false;
            }
        }
    }
}
