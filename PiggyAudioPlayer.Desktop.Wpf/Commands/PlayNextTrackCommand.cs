using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands
{
    public class PlayNextTrackCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _viewModel;

        public PlayNextTrackCommand(AudioPlayerViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object parameter)
        {
            // stops audio
            //if(_viewModel.AudioPlayerState == AudioPlayerState.Playing)
            //{
            //    _viewModel._audioPlayerService.StopAudio();
            //    _viewModel.StopTimer();
            //    _viewModel.AudioPlayerState = AudioPlayerState.Stopped;
            //}

            //_viewModel.LoadedTrack = Playlist.GetNextTrack();

            //_viewModel._audioPlayerService.AudioPath = _viewModel.AudioPath;
            //_viewModel._audioPlayerService.PlayAudio();

            //_viewModel.StartTimer();
            //_viewModel.AudioPlayerState = AudioPlayerState.Playing;
        }
    }
}
