using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class SaveUserSettingsCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _audioPlayerViewModel;
        private readonly IAudioPlayerSettingsProvider _audioPlayerSettings;

        public SaveUserSettingsCommand(
            AudioPlayerViewModel audioPlayerViewModel,
            IAudioPlayerSettingsProvider audioPlayerSettings
        )
        {
            _audioPlayerViewModel = audioPlayerViewModel;
            _audioPlayerSettings = audioPlayerSettings;
        }

        public override void Execute(object parameter)
        {
            _audioPlayerSettings.Volume = _audioPlayerViewModel.Volume;
        }
    }
}
