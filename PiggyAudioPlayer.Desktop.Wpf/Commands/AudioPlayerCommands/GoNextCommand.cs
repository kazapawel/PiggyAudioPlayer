using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands
{
    public class GoNextCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _viewModel;
        private readonly AudioPlayerService _audioPlayerService;
        //private readonly PlaylistService _playlistService;
        private readonly AudioPlayerExtendedEventService _eventService;

        public GoNextCommand(
            AudioPlayerViewModel viewModel,
            AudioPlayerService audioPlayerService,
            AudioPlayerExtendedEventService eventService
            //PlaylistService playlistService
        )
        {
            _viewModel = viewModel;
            _audioPlayerService = audioPlayerService;
            _eventService = eventService;
        }

        public override void Execute(object parameter)
        {
            if (!_audioPlayerService.IsStopped)
                _audioPlayerService.StopAudio();

            _eventService.RequestNextTrackEventPublish();
            //var nextTrack = _viewModel.ShuffleOn
            //    ? _playlistService.GetRandomTrack()
            //    : _playlistService.GetNextTrack();

            //if (nextTrack is null)
            //    return;

            //_audioPlayerService.PlayAudio(nextTrack.Path); // to do: handle null
        }
    }
}
