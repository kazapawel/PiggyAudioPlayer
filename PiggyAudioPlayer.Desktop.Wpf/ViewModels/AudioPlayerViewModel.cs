using AudioPlayerEngine;
using PiggyAudioPlayer.Desktop.Wpf.Commands;
using System.Windows.Input;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class AudioPlayerViewModel : ViewModelBase
    {
        public double Position
        {
            get => AudioPlayer.GetStreamPosition();
            set
            {
                AudioPlayer.SetStreamPosition(value);
            }
        }
        public AudioPlayer AudioPlayer { get; set; } = new AudioPlayer();
        public ICommand PlayPauseAudioCommand => new PlayPauseAudioCommand(this);
        public ICommand StopAudioCommand => new StopAudioCommand(this);
    }
}
