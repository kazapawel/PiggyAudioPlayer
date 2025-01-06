using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class LoadUserSettingsCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _audioPlayerViewModel;
        private readonly IAudioPlayerSettingsProvider _settingsService;

        public LoadUserSettingsCommand(
            AudioPlayerViewModel audioPlayerViewModel,
            IAudioPlayerSettingsProvider settingsService
        )
        {
            _audioPlayerViewModel = audioPlayerViewModel;
            _settingsService = settingsService;
        }

        public override void Execute(object parameter)
        {
            _audioPlayerViewModel.Volume = _settingsService.Volume;
        }
    }
}
