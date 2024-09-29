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

        /// <summary>
        /// Cached index of currently loaded track.
        /// </summary>
        private int _loadedIndex; //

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

            _eventService.RequestFirstTrackEvent += OnRequestFirstTrackEvent;
            _eventService.RequestNextTrackEvent += OnRequestNextTrackEvent;
            _eventService.RequestPreviousTrackEvent += OnRequestPreviousTrackEvent;
            _eventService.RequestRandomTrackEvent += OnRequestRandomTrackEvent;
        }

        private void OnAudioPlaybackStarted()
        {
            if (LoadedItem is null || LoadedItem.IsPlaying) // bool check for disable double property set
                return;

            LoadedItem.IsPlaying = true;
        }

        private void OnAudioPlaybackStopped()
        {
            if (LoadedItem is null || LoadedItem.IsPlaying) // bool check for disable double property set
                return;

            LoadedItem.IsPlaying = false;
        }

        private void OnAudioPlaybackEnded()
        {
            if (LoadedItem is null)
                return;

            // not used right now

            //LoadedItem.IsPlaying = false;
        }

        private void OnRequestFirstTrackEvent()
        {
            if (PlaylistItems is null || !PlaylistItems.Any()) 
                return;

            LoadedItem = PlaylistItems[0];
            _loadedIndex = 0;

            if (LoadedItem is not null)
            {
                _audioProvider.LoadedAudioPath = LoadedItem.Path;
                _audioProvider.LoadedTrackChangedPublish();
            } 
        }

        private void OnRequestNextTrackEvent()
        {
            // when pointer is after the end - do not go any further
            if (LoadedItem is null && _loadedIndex == PlaylistItems.Count)
                return;

            // set playing item flag
            if (LoadedItem is not null)
                LoadedItem.IsPlaying = false;

            // get next index
            _loadedIndex = PlaylistItems.IndexOf(LoadedItem) + 1;

            // get next track
            LoadedItem = _loadedIndex < PlaylistItems.Count
                ? PlaylistItems[_loadedIndex]
                : null;

            if (LoadedItem is not null)
                LoadedItem.IsPlaying = true;

            if (LoadedItem is not null)
            {
                _audioProvider.LoadedAudioPath = LoadedItem.Path;
                _audioProvider.LoadedTrackChangedPublish();
            } 
        }

        private void OnRequestPreviousTrackEvent()
        {
            // when pointer is before then start - do not go back any further
            if (LoadedItem is null && _loadedIndex < 0)
                return;

            // set playing item flag
            if (LoadedItem is not null)
                LoadedItem.IsPlaying = false;

            // get next index
            _loadedIndex = _loadedIndex == PlaylistItems.Count
                ? _loadedIndex = PlaylistItems.Count - 1 // pointer is after playlist end
                : PlaylistItems.IndexOf(LoadedItem) - 1;

            // get next track
            LoadedItem = _loadedIndex >= 0
                ? PlaylistItems[_loadedIndex]
                : null;

            if (LoadedItem is not null)
                LoadedItem.IsPlaying = true;

            if (LoadedItem is not null)
            {
                _audioProvider.LoadedAudioPath = LoadedItem.Path;
                _audioProvider.LoadedTrackChangedPublish();
            }
        }

        private void OnRequestRandomTrackEvent()
        {
            MessageBox.Show("PlaylistViewModel: OnRequestRandomTrackEvent");
        }

        public override void Dispose()
        {
            _audioPlayerService.AudioPlaybackStarted -= OnAudioPlaybackStarted;
            _audioPlayerService.AudioPlaybackStopped -= OnAudioPlaybackStopped;

            _eventService.RequestFirstTrackEvent += OnRequestFirstTrackEvent;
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
