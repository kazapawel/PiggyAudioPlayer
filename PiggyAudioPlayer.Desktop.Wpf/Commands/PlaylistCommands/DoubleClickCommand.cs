using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;
using System.Transactions;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands
{
    public class DoubleClickCommand : CommandBase
    {
        private readonly PlaylistViewModel _playlistViewModel;
        private readonly AudioPlayerService _audioPlayerService;

        public DoubleClickCommand(PlaylistViewModel playlistViewModel, 
            AudioPlayerService audioPlayerService
        )
        {
            _playlistViewModel = playlistViewModel;
            _audioPlayerService = audioPlayerService;
        }

        public override void Execute(object parameter)
        {
            if (parameter is null) 
                return;

            var _itemViewModel = parameter as PlaylistItemViewModel;

            if (!_audioPlayerService.IsStopped)
                _audioPlayerService.StopAudio();


            _itemViewModel.IsPlaying = true;
            _playlistViewModel.PlayingItem = _itemViewModel;

            _audioPlayerService.PlayAudio(_itemViewModel.Path);
        }
    }
}
