using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;

namespace PiggyAudioPlayer.Core.Commands.PlaylistCommands
{
    public class GetPlayingItemIndexCommand : CommandBase
    {
        private readonly PlaylistViewModel _viewModel;

        public GetPlayingItemIndexCommand(PlaylistViewModel playlistViewModel)
        {
            _viewModel = playlistViewModel;
        }

        public override void Execute(object parameter)
        {
            _viewModel.NotifyPropertyChanged(nameof(_viewModel.PlayingItemIndex));
        }
    }
}
