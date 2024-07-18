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
                // play if stopped
                if(_viewModel.AudioPlayerState == AudioPlayerState.Stopped)
                {
                    _viewModel.LoadedTrack ??= _viewModel.PlaylistViewModel.GoNextTrack();

                    // if there is no track from playlist
                    if (_viewModel.LoadedTrack is null)
                        return;

                    _viewModel._audioPlayerService.AudioPath = _viewModel.LoadedTrack.Path;
                    _viewModel._audioPlayerService.PlayAudio(); // throws if no path is set
                    _viewModel.StartTimer();
                    _viewModel.AudioPlayerState = AudioPlayerState.Playing;
                }

                // pause audio
                else if (_viewModel.AudioPlayerState == AudioPlayerState.Playing)
                {
                    _viewModel._audioPlayerService.PauseAudio();
                    _viewModel.StopTimer();
                    _viewModel.AudioPlayerState = AudioPlayerState.Paused;
                }

                // resume paused
                else if(_viewModel.AudioPlayerState == AudioPlayerState.Paused)
                {
                    _viewModel._audioPlayerService.PlayAudio();
                    _viewModel.StartTimer();
                    _viewModel.AudioPlayerState = AudioPlayerState.Playing;
                }
            }
            catch(AudioPathNotSetException e)
            {
                // if there is no path set just return for now
                // TO DO: error info for user
                return;
            }
            catch (Exception e)
            {
                // TO DO: implement
                throw;
            };
        }
    }
}
