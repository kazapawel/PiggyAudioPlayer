using PiggyAudioPlayer.Desktop.Wpf.Models.Domain;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using System.Configuration;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class AudioFileViewModel : ViewModelBase
    {
        private readonly AudioPlayerService _audioPlayerService;
        private readonly AudioProviderStore _audioProviderStore;
        private readonly PlaylistService _playlistService;
        private AudioFileMetadata model;

        public string Title => model?.Title;
        public string Artist => model?.Artist ?? string.Empty;
        public string Album => model?.Album ?? string.Empty;
        public string Description => model?.Description ?? string.Empty;
        public string AudioChannels => model?.AudioChannels.ToString() ?? string.Empty;
        public string AudioChannelsDescription => model is not null ? model?.AudioChannels > 1 ? "stereo" : "mono" : string.Empty;
        public string AudioSampleRate => model?.AudioSampleRate.ToString() ?? string.Empty; // Hz
        public string BitsPerSample => model?.BitsPerSample.ToString() ?? string.Empty;
        //public string FileProperties => $"{model.Description} | {(model.AudioChannels > 1 ? "stereo" : "mono")} | {model.AudioSampleRate} Hz | {model.BitsPerSample}";

        public AudioFileViewModel(
            AudioPlayerService audioPlayerService,
            AudioProviderStore audioProviderStore,
            PlaylistService playlistService
        )
        {
            _audioProviderStore = audioProviderStore;
            _audioPlayerService = audioPlayerService;
            _playlistService = playlistService;

            _audioPlayerService.AudioPlaybackStartedPreview += OnAudioPlaybackStartedPreview;
            _audioPlayerService.AudioPlaybackStopped += OnAudioPlaybackStopped;
            _audioPlayerService.AudioPlaybackEnded += OnAudioPlaybackStopped;
        }

        private void OnAudioPlaybackStartedPreview()
        {
            model = _playlistService.GetAudioFileByPath(_audioProviderStore.LoadedAudioPath);
            NotifyPropertyChanged(null);
        }

        private void OnAudioPlaybackStopped()
        {
            model = null;
            NotifyPropertyChanged(null);
        }

        public override void Dispose()
        {
            _audioPlayerService.AudioPlaybackStartedPreview -= OnAudioPlaybackStartedPreview;
            _audioPlayerService.AudioPlaybackStopped -= OnAudioPlaybackStopped;
            _audioPlayerService.AudioPlaybackEnded -= OnAudioPlaybackStopped;

            base.Dispose();
        }
    }
}
