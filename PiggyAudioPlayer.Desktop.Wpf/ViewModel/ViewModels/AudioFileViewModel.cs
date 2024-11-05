using PiggyAudioPlayer.Desktop.Wpf.Model.AudioFile;
using PiggyAudioPlayer.Desktop.Wpf.ViewModel.Services;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModel.ViewModels
{
    public class AudioFileViewModel : ViewModelBase
    {
        private readonly AudioPlayerService _audioPlayerService;
        private readonly AudioProviderStore _audioProviderStore;
        private readonly PlaylistService _playlistService;
        private AudioFileDto _model;

        public string Title => _model?.Title;
        public string Artist => _model?.Artist ?? string.Empty;
        public string Album => _model?.Album ?? string.Empty;
        public string Description => _model?.Description ?? string.Empty;
        public string AudioChannels => _model?.AudioChannels.ToString() ?? string.Empty;
        public string AudioChannelsDescription => _model is not null ? _model?.AudioChannels > 1 ? "stereo" : "mono" : string.Empty;
        public string AudioSampleRate => _model?.AudioSampleRate.ToString() ?? string.Empty; // Hz
        public string BitsPerSample => _model?.BitsPerSample.ToString() ?? string.Empty;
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
            _model = _playlistService.GetAudioFileByPath(_audioProviderStore.LoadedAudioPath); // maybe async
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
