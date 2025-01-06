using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class LoadUserSettingsCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _audioPlayerViewModel;
        private readonly IAudioPlayerSettingsProvider _audioPlayerSettings;

        public LoadUserSettingsCommand(
            AudioPlayerViewModel audioPlayerViewModel,
            IAudioPlayerSettingsProvider audioPlayerSettings
        )
        {
            _audioPlayerViewModel = audioPlayerViewModel;
            _audioPlayerSettings = audioPlayerSettings;
        }

        public override void Execute(object parameter)
        {
            _audioPlayerViewModel.Volume = _audioPlayerSettings.Volume;
        }
    }
}
