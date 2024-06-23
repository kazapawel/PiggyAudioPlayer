using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;
using System.Diagnostics;
using System.Windows;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands
{
    public class PlayPauseAudioCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _viewModel;

        public PlayPauseAudioCommand(AudioPlayerViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object parameter)
        {
            _viewModel.AudioPlayer.PlayAudio();
            _viewModel.StartTimer();

            Debug.WriteLine("Playing");
        }
    }
}
