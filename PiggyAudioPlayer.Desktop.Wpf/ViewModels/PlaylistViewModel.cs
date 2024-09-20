using PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class PlaylistViewModel : ViewModelBase
    {
        #region PrivateFields

        private readonly PlaylistService _playlistService;
        private readonly AudioPlayerService _audioPlayerService;
        private readonly AudioPlayerExtendedEventService _eventService;
        private readonly AudioProviderStore _audioProvider;
        private long _loadedIndex; // cached index of currently loaded track

        #endregion
        #region Properties

        /// <summary>
        ///     Currently selected playlist (there will be many tabs with playlists).
        /// </summary>
        public ObservableCollection<PlaylistItemViewModel> PlaylistItems { get; set; }

        /// <summary>
        ///     Highlighted item in currently selected playlist.
        /// </summary>
        public PlaylistItemViewModel SelectedItem { get; set; }

        /// <summary>
        ///     Currently loaded track (from all future playlists).
        /// </summary>
        public PlaylistItemViewModel LoadedItem { get; set; }

        #endregion
        #region Commands

        public ICommand LoadItemsCommand { get; set; }
        public ICommand DoubleClickCommand { get; set; }

        #endregion

        /// <summary>
        ///     Default constructor.
        /// </summary>
        public PlaylistViewModel(
            PlaylistService playlistService,
            AudioPlayerService audioPlayerService,
            AudioPlayerExtendedEventService eventService,
            AudioProviderStore audioProvider
        )
        {
            _playlistService = playlistService;
            _audioPlayerService = audioPlayerService;
            _eventService = eventService;
            _audioProvider = audioProvider;

            PlaylistItems = new ObservableCollection<PlaylistItemViewModel>();
            LoadItemsCommand = new LoadItemsCommand(this, _playlistService, _audioProvider);
            DoubleClickCommand = new DoubleClickCommand(this, _audioProvider);

            _audioPlayerService.AudioPlaybackStarted += OnAudioPlaybackStarted;
            _audioPlayerService.AudioPlaybackStopped += OnAudioPlaybackStopped;
            _audioPlayerService.AudioPlaybackEnded += OnAudioPlaybackEnded;

            _eventService.RequestNextTrackEvent += OnRequestNextTrackEvent;
            _eventService.RequestPreviousTrackEvent += OnRequestPreviousTrackEvent;
            _eventService.RequestRandomTrackEvent += OnRequestRandomTrackEvent;
        }

        private void OnAudioPlaybackStarted()
        {
            if (LoadedItem is null)
                return;

            LoadedItem.IsPlaying = true;

        }

        private void OnAudioPlaybackStopped()
        {
            if (LoadedItem is null)
                return;

            LoadedItem.IsPlaying = false;
        }

        private void OnAudioPlaybackEnded()
        {
            if (LoadedItem is null)
                return;

            //LoadedItem.IsPlaying = false;
        }

        private void OnRequestNextTrackEvent()
        {
            if (LoadedItem is null)
                return;

            LoadedItem.IsPlaying = false;

            var nextIndex = PlaylistItems.IndexOf(LoadedItem) + 1;

            LoadedItem = nextIndex < PlaylistItems.Count()
                ? PlaylistItems[nextIndex]
                : null;

            _audioProvider.LoadedAudioPath = LoadedItem is null ? string.Empty : LoadedItem.Path;
            _audioProvider.LoadedTrackChangedPublish();
        }
        private void OnRequestPreviousTrackEvent()
        {
            MessageBox.Show("PlaylistViewModel: OnRequestPreviousTrackEvent");
            //_audioProvider.LoadedTrackChangedPublish();
            //_playlistService.LoadTrackEventPublish();
        }

        private void OnRequestRandomTrackEvent()
        {
            MessageBox.Show("PlaylistViewModel: OnRequestRandomTrackEvent");
            //_audioProvider.LoadedTrackChangedPublish();
            //_playlistService.LoadTrackEventPublish();
        }

        public override void Dispose()
        {
            _audioPlayerService.AudioPlaybackStarted -= OnAudioPlaybackStarted;
            _audioPlayerService.AudioPlaybackStopped -= OnAudioPlaybackStopped;

            _eventService.RequestNextTrackEvent -= OnRequestNextTrackEvent;
            _eventService.RequestPreviousTrackEvent -= OnRequestPreviousTrackEvent;
            _eventService.RequestRandomTrackEvent -= OnRequestRandomTrackEvent;

            base.Dispose();
        }




        /// <summary>
        /// Adds tracks to observable collection.
        /// </summary>
        /// <param name="tracksPaths"></param>
        /// <returns></returns>
        //public async Task AddTracksToPlaylistAsync(IEnumerable<string> tracksPaths)
        //{
        //    Info = true;

        //    SongsListObservable = await Task.Run(() => AddItems(tracksPaths));

        //    //CollectionChanged does not work for new-ing collection
        //    OnPropertyChanged(nameof(SongsListObservable));

        //    //Raises property changed on read only property
        //    OnPropertyChanged(nameof(Items));

        //    Info = false;

        //    GC.Collect();
        //}

        /// <summary>
        /// 
        /// </summary>
        //private ObservableCollection<PlaylistItemViewModel> AddItems(IEnumerable<string> tracksPaths)
        //{
        //    var tracksCollection = new ObservableCollection<PlaylistItemViewModel>();

        //    // adds present items to new collection
        //    foreach (var item in Playlist)
        //        tracksCollection.Add(item);

        //    // creates and adds new items
        //    foreach (var path in tracksPaths)
        //    {
        //        var track = new PlaylistItemViewModel();
        //        tracksCollection.Add(track);
        //    }

        //    return tracksCollection;
        //}
    }
}
