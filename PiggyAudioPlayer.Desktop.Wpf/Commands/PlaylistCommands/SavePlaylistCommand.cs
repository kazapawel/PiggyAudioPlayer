using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using System.Windows.Forms;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands
{
    public class SavePlaylistCommand : CommandBase
    {
        
        public override void Execute(object parameter)
        {
            MessageBox.Show("Save");
        }
    }
}
