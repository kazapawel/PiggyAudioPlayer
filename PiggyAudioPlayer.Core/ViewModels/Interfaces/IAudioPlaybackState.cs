using PiggyAudioPlayer.Core.ViewModels;

namespace PiggyAudioPlayer.Core.ViewModels.Interfaces
{
    public interface IAudioPlaybackState
    {
        AudioPlayerState AudioPlayerState { get; set; }
    }
}
