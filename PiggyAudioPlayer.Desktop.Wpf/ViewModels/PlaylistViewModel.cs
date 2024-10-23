using PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Timers;
using System.Windows.Input;
using Timer = System.Timers.Timer;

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
        ///     Random track index generating
        /// </summary>
        private readonly Random _random;

        /// <summary>
        ///     Selected track.
        /// </summary>
        private PlaylistItemViewModel _loadedItem;

        /// <summary>
        ///     Cached index of currently loaded track.
        /// </summary>
        private int _loadedIndex;

        /// <summary>
        ///     Debounce timer for delaying track change.
        /// </summary>
        private readonly Timer _debounceTimer;

        /// <summary>
        ///     Flag used by _debounceTimer.
        /// </summary>
        private bool _callFlag;

        private PlaylistItemViewModel _doubleClickedItem;
        private PlaylistItemViewModel _movedItem;
        private IEnumerable<string> _incomingFilesPaths;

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
        ///     Quantity of items in playlist.
        /// </summary>
        public long ItemsQuantity => PlaylistItems.Count;


        public PlaylistItemViewModel DoubleClickedItem
        {
            get => _doubleClickedItem;
            set
            {
                _doubleClickedItem = value;
                SetLoadedItem();
            }
        }

        public IEnumerable<string> IncomingFilesPaths
        {
            get => _incomingFilesPaths;
            set
            {
                _incomingFilesPaths = value;
                LoadItemsIntoPlaystlist(value);
            }
        }

        public PlaylistItemViewModel TargetItem { get; set; }

        public PlaylistItemViewModel MovedItem
        {
            get => _movedItem;
            set
            {
                if (value is null)
                    return;

                _movedItem = value;
                OnMovedItemChanged();
            }
        }

        #endregion
        #region Commands

        public ICommand LoadPlaylistCommand { get; set; }
        public ICommand RemoveItemsCommand { get; set; }
        public ICommand ClearPlaylistCommand { get; set; }
        public ICommand SavePlaylistCommand { get; set; }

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
            _random = new Random();
            _incomingFilesPaths = [];

            PlaylistItems = [];
            PlaylistItems.CollectionChanged += OnPlaylistItemsChanged;

            LoadPlaylistCommand = new LoadPlaylistCommand(this, _playlistService);
            SavePlaylistCommand = new SavePlaylistCommand(this, _playlistService);
            RemoveItemsCommand = new RemoveItemsCommand(this);
            ClearPlaylistCommand = new ClearPlaylistCommand(this);

            _audioPlayerService.AudioPlaybackStartedPreview += OnAudioPlaybackStartedPreview;
            _audioPlayerService.AudioPlaybackStoppedPreview += OnAudioPlaybackStopped;
            _audioPlayerService.AudioPlaybackEnded += OnAudioPlaybackEnded;

            _eventService.RequestFirstTrackEvent += OnRequestFirstTrackEvent;
            _eventService.RequestNextTrackEvent += OnRequestNextTrackEvent;
            _eventService.RequestPreviousTrackEvent += OnRequestPreviousTrackEvent;
            _eventService.RequestRandomTrackEvent += OnRequestRandomTrackEvent;

            _debounceTimer = new Timer { Interval = 160, AutoReset = false };
            _debounceTimer.Elapsed += TimerCallback;
            _callFlag = true;
        }

        #region AudioPlayerEventHandlers

        private void OnAudioPlaybackStartedPreview()
        {
            if (_loadedItem is null || _loadedItem.IsPlaying)
                return;

            _loadedItem.IsPlaying = true;
        }

        private void OnAudioPlaybackStopped()
        {
            if (_loadedItem is null)
                return;

            _loadedItem.IsPlaying = false;
        }

        private void OnAudioPlaybackEnded()
        {
            if (_loadedItem is null)
                return;

            // not used right now

            //LoadedItem.IsPlaying = false;
        }

        private void OnRequestFirstTrackEvent()
        {
            if (PlaylistItems is null || !PlaylistItems.Any())
                return;

            _loadedItem = PlaylistItems[0];
            _loadedIndex = 0;

            _audioProvider.LoadedAudioPath = _loadedItem.Path;
        }

        private void OnRequestNextTrackEvent()
        {
            // when pointer is after the end - do not go any further
            if (_loadedItem is null && _loadedIndex == PlaylistItems.Count)
                return;

            // set playing item flag
            if (_loadedItem is not null)
                _loadedItem.IsPlaying = false;

            // get next index
            _loadedIndex = PlaylistItems.IndexOf(_loadedItem) + 1;

            // get next track
            _loadedItem = _loadedIndex < PlaylistItems.Count
                ? PlaylistItems[_loadedIndex]
                : null;

            // update here when _debounceTimer is used
            if (_loadedItem is not null)
                _loadedItem.IsPlaying = true;

            _debounceTimer.Stop();
            _callFlag = true;
            _debounceTimer.Start();

            // uncomment this if _debounceTimer is not used:
            //_audioProvider.LoadedAudioPath = LoadedItem is null
            //    ? String.Empty
            //    : LoadedItem.Path;
        }

        private void OnRequestPreviousTrackEvent()
        {
            // when pointer is before then start - do not go back any further
            if (_loadedItem is null && _loadedIndex < 0)
                return;

            // set playing item flag
            if (_loadedItem is not null)
                _loadedItem.IsPlaying = false;

            // get next index
            _loadedIndex = _loadedIndex == PlaylistItems.Count
                ? _loadedIndex = PlaylistItems.Count - 1 // pointer is after playlist end
                : PlaylistItems.IndexOf(_loadedItem) - 1;

            // get next track
            _loadedItem = _loadedIndex >= 0
                ? PlaylistItems[_loadedIndex]
                : null;

            // update here when _debounceTimer is used
            if (_loadedItem is not null)
                _loadedItem.IsPlaying = true;

            _debounceTimer.Stop();
            _callFlag = true;
            _debounceTimer.Start();

            // uncomment this if _debounceTimer is not used:
            //_audioProvider.LoadedAudioPath = LoadedItem is null
            //    ? String.Empty
            //    : LoadedItem.Path;
        }

        private void OnRequestRandomTrackEvent()
        {
            if (PlaylistItems is null || !PlaylistItems.Any())
                return;

            // set playing item flag
            if (_loadedItem is not null)
                _loadedItem.IsPlaying = false;

            _loadedItem = PlaylistItems[_random.Next(PlaylistItems.Count)];

            // update here when _debounceTimer is used
            if (_loadedItem is not null)
                _loadedItem.IsPlaying = true;

            _debounceTimer.Stop();
            _callFlag = true;
            _debounceTimer.Start();


            // old code for testing:
            //if (PlaylistItems is null || !PlaylistItems.Any())
            //    return;

            //LoadedItem = PlaylistItems[_random.Next(PlaylistItems.Count)];

            //_audioProvider.LoadedAudioPath = LoadedItem.Path;
        }

        #endregion
        #region PropertiesChangeEventHandlers

        /// <summary>
        ///     Raise PropertyChange on all properties.
        /// </summary>
        private void OnPlaylistItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            NotifyPropertyChanged(nameof(ItemsQuantity));
        }

        /// <summary>
        ///     Sets _loadedItem from DoubleClickedItem.
        /// </summary>
        private void SetLoadedItem()
        {
            if (DoubleClickedItem is null)
                return;

            if (_loadedItem is not null)
                _loadedItem.IsPlaying = false;

            _loadedItem = DoubleClickedItem;

            _audioProvider.LoadedAudioPath = _loadedItem.Path;
        }

        private void LoadItemsIntoPlaystlist(IEnumerable<string> paths)
        {
            if (paths is null || !paths.Any())
                return;

            foreach (var path in paths)
            {
                var track = _playlistService.GetAudioFileByPath(path);
                PlaylistItems.Add(new PlaylistItemViewModel(track));
            }
        }

        private void OnMovedItemChanged()
        {
            PlaylistItems.Move(PlaylistItems.IndexOf(MovedItem), PlaylistItems.IndexOf(TargetItem));
        }

        #endregion

        /// <summary>
        ///     Loads next track path into provider.
        /// </summary>
        private void TimerCallback(object? sender, ElapsedEventArgs e)
        {
            if (!_callFlag)
                return;

            _audioProvider.LoadedAudioPath = _loadedItem is null
                ? String.Empty
                : _loadedItem.Path;

            _callFlag = false;
        }

        /// <summary>
        ///     Clean up.
        /// </summary>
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
    }
}
