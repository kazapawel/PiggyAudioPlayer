using PiggyAudioPlayer.Core.ViewModels;

namespace PiggyAudioPlayer.Core.Interfaces
{
    public interface IAudioPlaybackState
    {
        AudioPlayerState AudioPlayerState { get; set; }
    }
}
