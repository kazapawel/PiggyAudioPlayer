using AudioPlayerEngine.Exceptions;
using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands
{
    public class PlayPauseAudioCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _viewModel;
        private readonly AudioPlayerEventService _audioPlayerEventService;
        private readonly LoadedAudioStore _loadedAudioService;

        public PlayPauseAudioCommand(
            AudioPlayerViewModel viewModel,
            AudioPlayerEventService audioPlayerEventService,
            LoadedAudioStore loadedAudioService
        )
        {
            _viewModel = viewModel;
            _audioPlayerEventService = audioPlayerEventService;
            _loadedAudioService = loadedAudioService;
        }

        public override void Execute(object parameter)
        {
            try
            {
                // play if stopped
                if (_viewModel.AudioPlayerState == AudioPlayerState.Stopped)
                {

                    if (string.IsNullOrWhiteSpace(_loadedAudioService.AudioPath))
                    {
                        _audioPlayerEventService.PublishRequestAudio();
                        return;
                    }

                    // get parameters: path, volume, device_number
                    _viewModel._audioPlayerService.PlayAudio(_loadedAudioService.AudioPath); // throws if no path is set
                    _viewModel.StartTimer();
                    _viewModel.AudioPlayerState = AudioPlayerState.Playing;
                    _audioPlayerEventService.PublishPlayAudio();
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
