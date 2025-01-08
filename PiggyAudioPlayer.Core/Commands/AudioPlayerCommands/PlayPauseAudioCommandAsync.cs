using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;
using PiggyAudioPlayer.Core.ViewModels.Services;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class PlayPauseAudioCommandAsync : CommandBaseAsync
    {
        private readonly AudioPlayerViewModel _audioPlayerViewModel;
        private readonly IAudioPlayerService _audioPlayerService;
        private readonly AudioProviderStore _audioProvider;
        private readonly AudioPlayerEventService _eventService;

        public PlayPauseAudioCommandAsync(
            AudioPlayerViewModel audioPlayerViewModel,
            AudioPlayerService audioPlayerService,
            AudioProviderStore audioProvider,
            AudioPlayerEventService eventService
        )
        {
            _audioPlayerViewModel = audioPlayerViewModel;
            _audioPlayerService = audioPlayerService;
            _audioProvider = audioProvider;
            _eventService = eventService;
        }

        protected override async Task ExecuteAsync(object parameter)
        {
            try
            {
                // play if stopped
                if (_audioPlayerViewModel.AudioPlayerState == AudioPlayerState.Stopped)
                {
                    if (string.IsNullOrWhiteSpace(_audioProvider.LoadedAudioPath))
                    {
                        _eventService.PublishRequestFirstTrackEvent();
                    }
                    else
                    {
                        // async init then sync play
                        await _audioPlayerService.PlayAudioAsync(_audioProvider.LoadedAudioPath);
                    }

                }

                // pause audio
                else if (_audioPlayerViewModel.AudioPlayerState == AudioPlayerState.Playing)
                    _audioPlayerService.PauseAudio();

                // resume paused
                else if (_audioPlayerViewModel.AudioPlayerState == AudioPlayerState.Paused)
                    _audioPlayerService.ResumeAudio();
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
