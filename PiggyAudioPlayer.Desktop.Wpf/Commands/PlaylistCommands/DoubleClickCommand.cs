using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands
{
    public class DoubleClickCommand : CommandBase
    {
        private readonly PlaylistViewModel _playlistViewModel;
        private readonly AudioProviderStore _audioProvider;

        public DoubleClickCommand(PlaylistViewModel playlistViewModel, 
            AudioProviderStore audioProviderStore
        )
        {
            _playlistViewModel = playlistViewModel;
            _audioProvider = audioProviderStore;
        }

        public override void Execute(object parameter)
        {
            if (parameter is null) 
                return;

            var _itemViewModel = parameter as PlaylistItemViewModel;

            if (_playlistViewModel.LoadedItem is not null)
                _playlistViewModel.LoadedItem.IsPlaying = false;

            //_itemViewModel.IsPlaying = true; // for faster response: set flag before start playing
            
            _audioProvider.LoadedAudioPath = _itemViewModel.Path;
            _playlistViewModel.LoadedItem = _itemViewModel;

            _audioProvider.LoadedTrackChangedPublish();
        }
    }
}
