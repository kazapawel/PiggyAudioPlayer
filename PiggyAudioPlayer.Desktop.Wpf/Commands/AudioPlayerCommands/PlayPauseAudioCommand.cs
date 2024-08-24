using AudioPlayerEngine.Exceptions;
using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands
{
    public class PlayPauseAudioCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _viewModel;
        private readonly LoadedAudioService _loadedAudioService;

        public PlayPauseAudioCommand(
            AudioPlayerViewModel viewModel, 
            LoadedAudioService loadedAudioService
        )
        {
            _viewModel = viewModel;
            _loadedAudioService = loadedAudioService;
        }

        public override void Execute(object parameter)
        {
            try
            {
                // play if stopped
                if (_viewModel.AudioPlayerState == AudioPlayerState.Stopped)
                {
                    //// load new track if there is none
                    //if (_viewModel.PlaylistViewModel.LoadedItem is null)
                    //    _viewModel.PlaylistViewModel.SetNextItem();

                    //// TO DO: temporary solution
                    //if (_viewModel.PlaylistViewModel.LoadedItem is null)
                    //    return;

                    //_viewModel.PlaylistViewModel.LoadedItem.IsPlaying = true;

                    // get parameters: path, volume, device_number

                    // play audio
                    _viewModel._audioPlayerService.PlayAudio(_loadedAudioService.AudioPath); // throws if no path is set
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
                else if (_viewModel.AudioPlayerState == AudioPlayerState.Paused)
                {
                    _viewModel._audioPlayerService.ResumeAudio();
                    _viewModel.StartTimer();
                    _viewModel.AudioPlayerState = AudioPlayerState.Playing;
                }
            }
            catch (AudioPathNotSetException e)
            {
                // if there is no path set just return for now
                // TO DO: error info for user
                return;
            }
            catch
            {
                // TO DO: implement something
                throw;
            };
        }
    }
}
