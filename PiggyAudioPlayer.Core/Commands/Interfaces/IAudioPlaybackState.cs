using PiggyAudioPlayer.Core.ViewModels;

namespace PiggyAudioPlayer.Core.Commands.Interfaces
{
    public interface IAudioPlaybackState
    {
        AudioPlayerState AudioPlayerState { get; set; }
    }
}
