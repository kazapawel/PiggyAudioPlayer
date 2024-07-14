using AudioPlayerEngine.Exceptions;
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
            try
            {
                // pause audio
                if (_viewModel.AudioPlayerState == AudioPlayerState.Playing)
                {
                    _viewModel._audioPlayerService.PauseAudio();
                    _viewModel.StopTimer();
                    _viewModel.AudioPlayerState = AudioPlayerState.Paused;
                }

                // resume paused
                else if (_viewModel.AudioPlayerState == AudioPlayerState.Paused)
                {
                    _viewModel._audioPlayerService.PlayAudio();
                    _viewModel.StartTimer();
                    _viewModel.AudioPlayerState = AudioPlayerState.Playing;
                }

                // if audio is stopped
                else
                {
                    if (String.IsNullOrWhiteSpace(_viewModel.AudioPath))
                        _viewModel.RequestNextTrack();

                    //if (_viewModel.LoadedTrackPath is null)
                    //    return;

                    _viewModel._audioPlayerService.AudioPath = _viewModel.AudioPath;
                    _viewModel._audioPlayerService.PlayAudio();
                    _viewModel.StartTimer();
                    _viewModel.AudioPlayerState = AudioPlayerState.Playing;
                }


            }
            catch(AudioPathNotSetException e)
            {

            }
            catch (Exception e)
            {
                // TO DO: implement
                throw;
            };
        }
    }
}
