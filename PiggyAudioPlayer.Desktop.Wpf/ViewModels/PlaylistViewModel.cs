using PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System; 
using System.Timers;
using Timer = System.Timers.Timer;
using System.Collections.Specialized;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class PlaylistViewModel : ViewModelBase
    {
        #region PrivateFields

        private readonly PlaylistService _playlistService;
        private readonly AudioPlayerService _audioPlayerService;
        private readonly AudioPlayerExtendedEventService _eventService;
        private readonly AudioProviderStore _audioProvider;
        private readonly Random _random; // for random track index generating

        /// <summary>
        /// Cached index of currently loaded track.
        /// </summary>
        private int _loadedIndex;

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

        public long ItemsQuantity => PlaylistItems.Count;

        #endregion
        #region Commands

        public ICommand LoadItemsCommand { get; set; }
        public ICommand DoubleClickCommand { get; set; }

        #endregion

        private Timer _debounceTimer;
        private bool callFlag;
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
            _random = new Random();

            PlaylistItems = new ObservableCollection<PlaylistItemViewModel>();
            LoadItemsCommand = new LoadItemsCommand(this, _playlistService, _audioProvider);
            DoubleClickCommand = new DoubleClickCommand(this, _audioProvider);
            PlaylistItems.CollectionChanged += OnPlaylistItemsChanged;

            _audioPlayerService.AudioPlaybackStartedPreview += OnAudioPlaybackStartedPreview;
            _audioPlayerService.AudioPlaybackStoppedPreview += OnAudioPlaybackStopped;
            _audioPlayerService.AudioPlaybackEnded += OnAudioPlaybackEnded;

            _eventService.RequestFirstTrackEvent += OnRequestFirstTrackEvent;
            _eventService.RequestNextTrackEvent += OnRequestNextTrackEvent;
            _eventService.RequestPreviousTrackEvent += OnRequestPreviousTrackEvent;
            _eventService.RequestRandomTrackEvent += OnRequestRandomTrackEvent;

            _debounceTimer = new Timer(160);
            _debounceTimer.AutoReset = false;
            _debounceTimer.Elapsed += timerCallback;
            callFlag = true;
        }

        private void OnPlaylistItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            NotifyPropertyChanged(nameof(ItemsQuantity));
        }

        private void timerCallback(object? sender, ElapsedEventArgs e)
        {
            if (!callFlag)
                return;

            _audioProvider.LoadedAudioPath = LoadedItem is null
                ? String.Empty
                : LoadedItem.Path;

            callFlag = false;
        }


        private void OnAudioPlaybackStartedPreview()
        {
            if (LoadedItem is null || LoadedItem.IsPlaying)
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

            // not used right now

            //LoadedItem.IsPlaying = false;
        }

        private void OnRequestFirstTrackEvent()
        {
            if (PlaylistItems is null || !PlaylistItems.Any()) 
                return;

            LoadedItem = PlaylistItems[0];
            _loadedIndex = 0;

            _audioProvider.LoadedAudioPath = LoadedItem.Path;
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

            if (LoadedItem != null) LoadedItem.IsPlaying = true;

            _debounceTimer.Stop();
            callFlag = true;
            _debounceTimer.Start();

            //_audioProvider.LoadedAudioPath = LoadedItem is null
            //    ? String.Empty
            //    : LoadedItem.Path;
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

            if (LoadedItem != null) LoadedItem.IsPlaying = true;

            _debounceTimer.Stop();
            callFlag = true;
            _debounceTimer.Start();

            //_audioProvider.LoadedAudioPath = LoadedItem is null
            //    ? String.Empty
            //    : LoadedItem.Path;
        }

        private void OnRequestRandomTrackEvent()
        {
            if (PlaylistItems is null || !PlaylistItems.Any())
                return;

            LoadedItem = PlaylistItems[_random.Next(PlaylistItems.Count)];

            _audioProvider.LoadedAudioPath = LoadedItem.Path;
        }

        public override void Dispose()
        {
            _audioPlayerService.AudioPlaybackStarted -= OnAudioPlaybackStartedPreview;
            _audioPlayerService.AudioPlaybackStopped -= OnAudioPlaybackStopped;
            _audioPlayerService.AudioPlaybackStoppedPreview -= OnAudioPlaybackStopped;
            _audioPlayerService.AudioPlaybackEnded -= OnAudioPlaybackEnded;

            _eventService.RequestFirstTrackEvent -= OnRequestFirstTrackEvent;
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
