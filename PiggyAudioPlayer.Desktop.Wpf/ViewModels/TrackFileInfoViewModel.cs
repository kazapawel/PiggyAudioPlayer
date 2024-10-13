using PiggyAudioPlayer.Desktop.Wpf.Services;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class TrackFileInfoViewModel : ViewModelBase
    {
        private readonly AudioPlayerService _audioPlayerService;
        private readonly AudioProviderStore _audioProviderStore;

        public string Ttile { get; }
        public string Artist { get; }
        public string Album { get; }
        public string Descritpion { get; }
        public string AudioChannels { get; }
        public string AudioSampleRate { get; }
        public string BitsPerSample { get; }
        //public string FileProperties => $"{model.Description} | {(model.AudioChannels > 1 ? "stereo" : "mono")} | {model.AudioSampleRate} Hz | {model.BitsPerSample}";
        
        public TrackFileInfoViewModel(
            AudioPlayerService audioPlayerService,
            AudioProviderStore audioProviderStore
        )
        {
            _audioProviderStore = audioProviderStore;
            _audioPlayerService = audioPlayerService;

            _audioPlayerService.AudioPlaybackStartedPreview += OnAudioPlaybackStartedPreview;
            _audioPlayerService.AudioPlaybackStopped += OnAudioPlaybackStopped;
            _audioPlayerService.AudioPlaybackEnded += OnAudioPlaybackEnded;
        }

        private void OnAudioPlaybackStartedPreview()
        {
            throw new NotImplementedException();
        }

        private void OnAudioPlaybackStopped()
        {
            throw new NotImplementedException();
        }

        private void OnAudioPlaybackEnded()
        {
            throw new NotImplementedException();
        }

        public override void Dispose()
        {
            _audioPlayerService.AudioPlaybackStartedPreview -= OnAudioPlaybackStartedPreview;
            _audioPlayerService.AudioPlaybackStopped -= OnAudioPlaybackStopped;
            _audioPlayerService.AudioPlaybackEnded -= OnAudioPlaybackEnded;

            base.Dispose();
        }
    }
}
