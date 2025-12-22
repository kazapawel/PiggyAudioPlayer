using PiggyAudioPlayer.Core.ViewModels;

namespace PiggyAudioPlayer.Core.Abstractions
{
    public interface IAudioPlaybackState
    {
        AudioPlayerState AudioPlayerState { get; set; }
    }
}
