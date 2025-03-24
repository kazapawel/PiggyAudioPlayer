using PiggyAudioPlayer.Core.Extensions;
using PiggyAudioPlayer.Core.Models.AudioFileMetadata;
using PiggyAudioPlayer.Core.ViewModels.Base;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using System.Runtime.InteropServices;

namespace PiggyAudioPlayer.Core.ViewModels
{
    public class AudioFileViewModel : ViewModelBase
    {
        private AudioFileMetadata _model;
        private readonly AudioPlayerEventService _eventService;
        private readonly AudioProviderStore _audioProviderStore;
        private readonly IAudioFileMetadataRepository _metadataRepository;

        public string Title => (_model?.Title ?? _model?.FileName) ?? string.Empty;
        public string Artist => _model?.Artist ?? string.Empty;
        public string Album => _model?.Album ?? string.Empty;
        public string Description => _model?.Description;// ?? string.Empty;
        public string AudioChannels => _model?.AudioChannels.ToString() ?? string.Empty;
        public string AudioChannelsDescription => _model is not null ? _model?.AudioChannels > 1 ? "stereo" : "mono" : string.Empty;
        public string AudioSampleRate => _model?.AudioSampleRate.ToString() ?? string.Empty; // Hz
        public string BitsPerSample => _model?.BitsPerSample.ToString() ?? string.Empty;
        public string AudioBitrate => _model?.AudioBitrate.ToString() ?? string.Empty;
        public string ArtistTitle => _model is null ? string.Empty : $"{_model.Artist} - {_model.Title}";

        private bool _isNotStopped;
        public bool IsNotStopped
        {
            get => _isNotStopped;
            set
            {
                if (_isNotStopped == value)
                    return;

                _isNotStopped = value;
                NotifyPropertyChanged(nameof(IsNotStopped));
            }
        }

        public AudioFileViewModel(
            IAudioFileMetadataRepository metadataRepository,
            AudioProviderStore audioProviderStore,
            AudioPlayerEventService eventService
        )
        {
            _metadataRepository = metadataRepository;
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
            _model = await _metadataRepository.GetAudioFileMetadataAsync(_audioProviderStore.LoadedAudioPath);
            NotifyPropertyChanged(null);
            IsNotStopped = true;
        }

        private void OnAudioPlaybackStopped()
        {
            _model = null;
            NotifyPropertyChanged(null);
            IsNotStopped = false;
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
