using PiggyAudioPlayer.Core.Extensions;
using PiggyAudioPlayer.Core.Models.AudioFileMetadata;
using PiggyAudioPlayer.Core.ViewModels.Base;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Services;

namespace PiggyAudioPlayer.Core.ViewModels
{
    public class AudioFileViewModel : ViewModelBase
    {
        private AudioFileMetadata _model;
        private readonly AudioPlayerService _audioPlayerService;
        private readonly AudioProviderStore _audioProviderStore;
        private readonly IAudioFileMetadataRepository _metadataRepository;
        public string Title => (_model?.Title ?? _model?.FileName) ?? string.Empty;
        public string Artist => _model?.Artist ?? string.Empty;
        public string Album => _model?.Album ?? string.Empty;
        public string Description => _model?.Description ?? string.Empty;
        public string AudioChannels => _model?.AudioChannels.ToString() ?? string.Empty;
        public string AudioChannelsDescription => _model is not null ? _model?.AudioChannels > 1 ? "stereo" : "mono" : string.Empty;
        public string AudioSampleRate => _model?.AudioSampleRate.ToString() ?? string.Empty; // Hz
        public string BitsPerSample => _model?.BitsPerSample.ToString() ?? string.Empty;

        // combine this in view
        public string FileProperties => $"{_model.Description} | {(_model.AudioChannels > 1 ? "stereo" : "mono")} | {_model.AudioSampleRate} Hz | {_model.BitsPerSample}";

        public AudioFileViewModel(
            AudioPlayerService audioPlayerService,
            AudioProviderStore audioProviderStore,
            IAudioFileMetadataRepository metadataRepository
        )
        {
            _audioProviderStore = audioProviderStore;
            _audioPlayerService = audioPlayerService;
            _metadataRepository = metadataRepository;

            _audioPlayerService.AudioPlaybackStartedPreview += OnAudioPlaybackStartedPreview;
            _audioPlayerService.AudioPlaybackStopped += OnAudioPlaybackStopped;
            _audioPlayerService.AudioPlaybackEnded += OnAudioPlaybackStopped;
        }

        private void OnAudioPlaybackStartedPreview()
        {
            OnAudioPlaybackStartedPreviewAsync().Await();
        }

        private async Task OnAudioPlaybackStartedPreviewAsync()
        {
            _model = await _metadataRepository.GetAudioFileMetadataAsync(_audioProviderStore.LoadedAudioPath);
            NotifyPropertyChanged(null);
        }

        private void OnAudioPlaybackStopped()
        {
            _model = null;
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
