using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands
{
    public class PlayPreviousTrackCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _viewModel;

        public PlayPreviousTrackCommand(AudioPlayerViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object parameter)
        {
        }
    }
}
