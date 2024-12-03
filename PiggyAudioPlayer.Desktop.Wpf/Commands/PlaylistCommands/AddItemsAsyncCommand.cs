using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Models.AudioFileMetadata;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands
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
        }
    }
}
