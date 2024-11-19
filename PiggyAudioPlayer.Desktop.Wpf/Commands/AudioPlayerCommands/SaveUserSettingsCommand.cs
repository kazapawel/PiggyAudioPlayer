using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.UserSettings;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands
{
    public class SaveUserSettingsCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _audioPlayerViewModel;
        private readonly UserSettingsService _userSettingsService;

        public SaveUserSettingsCommand(
            AudioPlayerViewModel audioPlayerViewModel,
            UserSettingsService userSettingsService
            )
        {
            _audioPlayerViewModel = audioPlayerViewModel;
            _userSettingsService = userSettingsService;
        }

        public override void Execute(object parameter)
        {
            _userSettingsService.Volume = _audioPlayerViewModel.Volume;
            _userSettingsService.SaveSettings();
        }
    }
}
