using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands
{
    public class PlayPauseAudioCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _viewModel;

        public PlayPauseAudioCommand(AudioPlayerViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object parameter)
        {
            // PK: TO DO: try catch and display errors

            if (_viewModel.AudioPlayerState == AudioPlayerState.Playing)
            {
                _viewModel.AudioPlayerState = AudioPlayerState.Paused;
                _viewModel._audioPlayerService.PauseAudio();
                _viewModel.StopTimer();
            }

            else if(_viewModel.AudioPlayerState == AudioPlayerState.Paused)
            {
                _viewModel.AudioPlayerState = AudioPlayerState.Playing;
                _viewModel._audioPlayerService.PlayAudio();
                _viewModel.StartTimer();
            }

            else
            {
                if (_viewModel.LoadedTrack is null)
                    _viewModel.RequestNextTrack();

                if (_viewModel.LoadedTrack is null)
                    return;

                _viewModel.AudioPlayerState = AudioPlayerState.Playing;
                _viewModel._audioPlayerService.AudioPath = "C:/Do De Te.mp3";
                _viewModel._audioPlayerService.PlayAudio();
                _viewModel.StartTimer();
            }
        }
        }
    }
}
