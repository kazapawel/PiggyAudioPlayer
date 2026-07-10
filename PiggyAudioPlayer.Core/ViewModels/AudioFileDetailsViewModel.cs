using PiggyAudioPlayer.Core.Extensions;
using PiggyAudioPlayer.Core.Models;
using PiggyAudioPlayer.Core.ViewModels.Base;
using PiggyAudioPlayer.Core.ViewModels.Communication;

namespace PiggyAudioPlayer.Core.ViewModels
{
    public class AudioFileDetailsViewModel : ViewModelBase
    {
        private AudioFile _model;
        private readonly AudioPlayerEventService _eventService;
        private readonly AudioProviderStore _audioProviderStore;

        public string Title => (_model?.Metadata?.Title ?? _model?.FileName) ?? string.Empty;
        public string Artist => _model?.Metadata?.Artist ?? string.Empty;
        public string Album => _model?.Metadata?.Album ?? string.Empty;
        public string Description => _model?.Metadata?.Description ?? string.Empty;
        public string AudioChannels => _model?.Metadata?.AudioChannels.ToString() ?? string.Empty;
        public string AudioChannelsDescription => _model?.Metadata?.AudioChannels > 1 ? "stereo" : "mono" ?? string.Empty;
        public string AudioSampleRate => _model?.Metadata?.AudioSampleRate.ToString() ?? string.Empty; // Hz
        public string BitsPerSample => _model?.Metadata?.BitsPerSample.ToString() ?? string.Empty;
        public string AudioBitrate => _model?.Metadata?.AudioBitrate.ToString() ?? string.Empty;
        public string ArtistTitle => _model?.Metadata is null
            ? string.Empty
            : string.IsNullOrEmpty(_model?.Metadata.Artist) && string.IsNullOrEmpty(_model?.Metadata.Title)
                ? _model?.FileName
                : $"{_model?.Metadata.Artist} - {_model?.Metadata.Title}";

        public string FileProperties => _model is null ? string.Empty : $"{_model.Metadata?.Description} | {(_model.Metadata?.AudioChannels > 1 ? "stereo" : "mono")} | {_model.Metadata?.AudioSampleRate} Hz | {_model.Metadata?.AudioBitrate}";
        public AudioFileDetailsViewModel(
            AudioProviderStore audioProviderStore,
            AudioPlayerEventService eventService
        )
        {
            _audioProviderStore = audioProviderStore;
            _eventService = eventService;

            _eventService.AudioPlaybackStartedPreview += OnAudioPlaybackStartedPreview;
            _eventService.AudioPlaybackStopped += OnAudioPlaybackStopped;
            _eventService.AudioPlaybackEnded += OnAudioPlaybackStopped;
        }

        private void OnAudioPlaybackStartedPreview()
        {
            OnAudioPlaybackStartedPreviewAsync().Await();
        }

        private async Task OnAudioPlaybackStartedPreviewAsync()
        {
            _model = _audioProviderStore.AudioFile;
            NotifyPropertyChanged(null);
        }

        private void OnAudioPlaybackStopped()
        {
            _model = null;
            NotifyPropertyChanged(null);
        }

        public override void Dispose()
        {
            _eventService.AudioPlaybackStartedPreview -= OnAudioPlaybackStartedPreview;
            _eventService.AudioPlaybackStopped -= OnAudioPlaybackStopped;
            _eventService.AudioPlaybackEnded -= OnAudioPlaybackStopped;

            base.Dispose();
        }
    }
}
