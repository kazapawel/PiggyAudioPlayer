using AudioPlayerEngine.Exceptions;
using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands
{
    public class PlayPauseAudioCommand : CommandBase
    {
        private readonly AudioPlayerService _audioPlayerService;
        private readonly AudioPlayerViewModel _viewModel;
        private readonly LoadedAudioStore _loadedAudioStore;
        private readonly AudioPlayerEventService _audioPlayerEventService;

        public PlayPauseAudioCommand(
            AudioPlayerService audioPlayerService,
            AudioPlayerViewModel viewModel,
            AudioPlayerEventService audioPlayerEventService
        )
        {
            _audioPlayerService = audioPlayerService;
            _viewModel = viewModel;
            _audioPlayerEventService = audioPlayerEventService;
        }

        public override void Execute(object parameter)
        {
            try
            {   // refactor to switch
                // play if stopped
                if (_viewModel.AudioPlayerState == AudioPlayerState.Stopped)
                {
                    if (string.IsNullOrWhiteSpace(_loadedAudioStore.AudioPath))
                    {
                        _audioPlayerEventService.PublishRequestAudio();
                        return;
                    }

                    // get parameters: path, volume, device_number
                    _audioPlayerService.PlayAudio(_loadedAudioStore.AudioPath); // throws if no path is set
                    _viewModel.StartTimer();
                    _viewModel.AudioPlayerState = AudioPlayerState.Playing;
                    
                    _audioPlayerEventService.PublishPlayAudio();
                }

                // pause audio
                else if (_viewModel.AudioPlayerState == AudioPlayerState.Playing)
                {
                    _audioPlayerService.PauseAudio();
                    _viewModel.StopTimer();
                    _viewModel.AudioPlayerState = AudioPlayerState.Paused;
                }

                // resume paused
                else if (_viewModel.AudioPlayerState == AudioPlayerState.Paused)
                {
                    _audioPlayerService.ResumeAudio();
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
