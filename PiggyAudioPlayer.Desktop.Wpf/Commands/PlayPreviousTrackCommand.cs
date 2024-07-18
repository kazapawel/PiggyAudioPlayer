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
            // stops audio
            if (_viewModel.AudioPlayerState != AudioPlayerState.Stopped)
            {
                _viewModel._audioPlayerService.StopAudio();
                _viewModel.StopTimer();
                _viewModel.AudioPlayerState = AudioPlayerState.Stopped;
            }

            _viewModel.LoadedTrack = _viewModel.ShuffleOn
                ? _viewModel.PlaylistViewModel.GoRandomTrack()
                : _viewModel.PlaylistViewModel.GoPreviousTrack();

            _viewModel._audioPlayerService.AudioPath = _viewModel.LoadedTrack.Path;
            _viewModel._audioPlayerService.PlayAudio();
            _viewModel.StartTimer();
            _viewModel.AudioPlayerState = AudioPlayerState.Playing;
        }
    }
}
