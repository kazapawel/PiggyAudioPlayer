//using PiggyAudioPlayer.Core.Commands.Base;
//using PiggyAudioPlayer.Core.ViewModels.Communication;
//using PiggyAudioPlayer.Core.ViewModels.Services;

//namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
//{
//    public class PlayPauseAudioCommand : CommandBase
//    {
//        private readonly AudioPlayerService _audioPlayerService;
//        private readonly AudioProviderStore _audioProvider;
//        private readonly AudioPlayerEventService _eventService;

//        public PlayPauseAudioCommand(
//            AudioPlayerService audioPlayerService,
//            AudioProviderStore audioProvider,
//            AudioPlayerExtendedEventService eventService
//        )
//        {
//            _audioPlayerService = audioPlayerService;
//            _audioProvider = audioProvider;
//            _eventService = eventService;
//        }

//        public override void Execute(object parameter)
//        {
//            try
//            {
//                // play if stopped
//                if (_audioPlayerService.IsStopped)
//                {
//                    if (string.IsNullOrWhiteSpace(_audioProvider.LoadedAudioPath))
//                        _eventService.RequestFirstTrackEventPublish();
//                    else
//                        _audioPlayerService.PlayAudio(_audioProvider.LoadedAudioPath); // throws if no path is set
//                }

//                // pause audio
//                else if (_audioPlayerService.IsPlaying)
//                    _audioPlayerService.PauseAudio();

//                // resume paused
//                else if (_audioPlayerService.IsPaused)
//                    _audioPlayerService.ResumeAudio();
//            }
//            catch
//            {
//                // TO DO: error service
//                throw;
//            };
//        }
//    }
//}
