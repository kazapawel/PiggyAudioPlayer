using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;
using PiggyAudioPlayer.Core.ViewModels.Services;
using System.IO;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class PlayPauseAudioCommandAsync : CommandBaseAsync
    {
        private readonly AudioPlayerViewModel _viewModel;
        private readonly IAudioPlayerService _audioPlayerService;
        private readonly AudioProviderStore _audioProvider;
        private readonly AudioPlayerEventService _eventService;

        public PlayPauseAudioCommandAsync(
            AudioPlayerViewModel viewModel,
            IAudioPlayerService audioPlayerService,
            AudioProviderStore audioProvider,
            AudioPlayerEventService eventService
        )
        {
            _viewModel = viewModel;
            _audioPlayerService = audioPlayerService;
            _audioProvider = audioProvider;
            _eventService = eventService;
        }

        protected override async Task ExecuteAsync(object parameter)
        {
            try // maybe switch
            {
                // play if stopped
                if (_viewModel.AudioPlayerState == AudioPlayerState.Stopped)
                {
                    if (string.IsNullOrWhiteSpace(_audioProvider.LoadedAudioPath))
                    {
                        _eventService.PublishRequestFirstTrackEvent(); // this can be before if
                    }
                    else
                    {
                        // async init then sync play
                        _eventService.PublishAudioPlaybackStartedPreview();

                        _viewModel.AudioPlayerState = AudioPlayerState.Playing;
                        
                        _audioPlayerService.Initialize(); // async
                        _audioPlayerService.PlayAudio(_audioProvider.LoadedAudioPath, _viewModel.Volume);// (float)(_volume / 100));
                        await _audioPlayerService.PlayAudioAsync(_audioProvider.LoadedAudioPath);
                    }

                }

                // pause audio
                else if (_viewModel.AudioPlayerState == AudioPlayerState.Playing)
                {
                    _viewModel.AudioPlayerState = AudioPlayerState.Paused;
                    _audioPlayerService.PauseAudio();

                    _eventService.PublishAudioPlaybackPaused();
                }

                // resume paused
                else if (_viewModel.AudioPlayerState == AudioPlayerState.Paused)
                {
                    _viewModel.AudioPlayerState = AudioPlayerState.Playing;
                    _audioPlayerService.ResumeAudio();

                    _eventService.PublishAudioPlaybackStarted();
                }
            }
            catch (Exception)
            {
                // TO DO: error service
                throw;
            };
        }




        //protected override async Task ExecuteAsync(object parameter)
        //{
        //    try
        //    {
        //        // play if stopped
        //        if (_audioPlayerService.IsStopped)
        //        {
        //            if (string.IsNullOrWhiteSpace(_audioProvider.LoadedAudioPath))
        //                _eventService.RequestFirstTrackEventPublish();
        //            else
        //                await _audioPlayerService.PlayAudioAsync(_audioProvider.LoadedAudioPath);
        //        }

            //        // pause audio
            //        else if (_audioPlayerService.IsPlaying)
            //            _audioPlayerService.PauseAudio();

            //        // resume paused
            //        else if (_audioPlayerService.IsPaused)
            //            _audioPlayerService.ResumeAudio();
            //    }
            //    catch (Exception)
            //    {
            //        // TO DO: error service
            //        throw;
            //    };
        }
    }
}
