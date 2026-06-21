using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Extensions;
using PiggyAudioPlayer.Core.Models;
using PiggyAudioPlayer.Core.ViewModels.Base;
using PiggyAudioPlayer.Core.ViewModels.Communication;

namespace PiggyAudioPlayer.Core.ViewModels
{
    public class AudioFileViewModel : ViewModelBase
    {
        private AudioFileMetadata _model;
        private readonly AudioPlayerEventService _eventService;
        private readonly AudioProviderStore _audioProviderStore;
        private readonly IAudioFileMetadataService _metadataRepository;

        public string Title => "";// (_model?.Title ?? _model?.FileName) ?? string.Empty;
        public string Artist => _model?.Artist ?? string.Empty;
        public string Album => _model?.Album ?? string.Empty;
        public string Description => _model?.Description ?? string.Empty;
        public string AudioChannels => _model?.AudioChannels.ToString() ?? string.Empty;
        public string AudioChannelsDescription => _model is not null ? _model?.AudioChannels > 1 ? "stereo" : "mono" : string.Empty;
        public string AudioSampleRate => _model?.AudioSampleRate.ToString() ?? string.Empty; // Hz
        public string BitsPerSample => _model?.BitsPerSample.ToString() ?? string.Empty;
        public string AudioBitrate => _model?.AudioBitrate.ToString() ?? string.Empty;
        public string ArtistTitle => "";
            //_model is null 
            //? string.Empty 
            //: string.IsNullOrEmpty(_model.Artist) && string.IsNullOrEmpty(_model.Title)
            //    ? _model.FileName
            //    : $"{_model.Artist} - {_model.Title}";

        public string FileProperties => _model is null ? string.Empty : $"{_model.Description} | {(_model.AudioChannels > 1 ? "stereo" : "mono")} | {_model.AudioSampleRate} Hz | {_model.AudioBitrate}";
        public AudioFileViewModel(
            IAudioFileMetadataService metadataRepository,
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
            // TO DO:
            var result =  await _metadataRepository.GetAudioFileMetadataAsync(_audioProviderStore.LoadedAudioPath);
            _model = result.Data;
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
