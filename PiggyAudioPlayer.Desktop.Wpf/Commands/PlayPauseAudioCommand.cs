using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using System.Windows;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands
{
    public class PlayPauseAudioCommand : CommandBase
    {
        public override void Execute(object parameter)
        {
            MessageBox.Show("Playing...");
        }
    }
}
