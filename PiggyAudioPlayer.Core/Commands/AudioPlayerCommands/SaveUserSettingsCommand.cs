using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.Services.Interfaces;
using PiggyAudioPlayer.Core.ViewModels;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class SaveUserSettingsCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _audioPlayerViewModel;
        private readonly IUserSettings _userSettingsService;

        public SaveUserSettingsCommand(
            AudioPlayerViewModel audioPlayerViewModel
            //IUserSettingsService userSettingsService
            )
        {
            _audioPlayerViewModel = audioPlayerViewModel;
            //_userSettingsService = userSettingsService;
        }

        public override void Execute(object parameter)
        {
            //_userSettingsService.Volume = _audioPlayerViewModel.Volume;
            //_userSettingsService.SaveSettings();
        }
    }
}
