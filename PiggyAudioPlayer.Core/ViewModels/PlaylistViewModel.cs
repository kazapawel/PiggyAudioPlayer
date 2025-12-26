using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.PlaylistCommands;
using PiggyAudioPlayer.Core.Models.AudioFileMetadata;
using PiggyAudioPlayer.Core.Models.Playlist;
using PiggyAudioPlayer.Core.ViewModels.Base;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Timers;
using System.Windows.Input;
using Timer = System.Timers.Timer;

namespace PiggyAudioPlayer.Core.ViewModels
{
    public class PlaylistViewModel : ViewModelBase, IPlaylist<PlaylistItemViewModel>
    {
        #region PrivateFields

        private readonly IPlaylistRepository _playlistRepository;
        private readonly IAudioFileMetadataRepository _metadataRepository;
        private readonly IPlaylistSettingsProvider _playlistSettings;
        private readonly AudioPlayerEventService _eventService;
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

        /// <summary>
        ///     For async commands.
        /// </summary>
        private bool _isBusy;

        private PlaylistItemViewModel _doubleClickedItem;
        private PlaylistItemViewModel _movedItem;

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

        /// <summary>
        ///     True for async operations.
        /// </summary>
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (value == _isBusy)
                    return;

                _isBusy = value;
                NotifyPropertyChanged(nameof(IsBusy));
            }
        }

        public PlaylistItemViewModel DoubleClickedItem
        {
            get => _doubleClickedItem;
            set
            {
                _doubleClickedItem = value;
                SetLoadedItem();
            }
        }

        public IEnumerable<string> IncomingFilesPaths { get; set; }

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

        public int PlayingItemIndex => PlaylistItems.IndexOf(_loadedItem);

        #endregion
        #region Commands

        public ICommand LoadPlaylistCommand { get; set; }
        public ICommand RemoveItemsCommand { get; set; }
        public ICommand ClearPlaylistCommand { get; set; }
        public ICommand SavePlaylistCommand { get; set; }
        public ICommand AddItemsAsyncCommand { get; set; }
        public ICommand GetPlayingItemIndexCommand { get; set; }

        #endregion

        /// <summary>
        ///     Default constructor.
        /// </summary>
        public PlaylistViewModel(
            IPlaylistRepository playlistRepository,
            IAudioFileMetadataRepository metadataRepository,
            IPlaylistSettingsProvider playlistSettings,
            AudioProviderStore audioProvider,
            IFileEnumerator fileEnumerator,
            ISupportedFileExtensionProvider extensionProvider,
            AudioPlayerEventService eventService
        )
        {
            _playlistRepository = playlistRepository;
            _metadataRepository = metadataRepository;
            _playlistSettings = playlistSettings;
            _audioProvider = audioProvider;
            _eventService = eventService;

            _random = new Random();

            PlaylistItems = [];
            PlaylistItems.CollectionChanged += OnPlaylistItemsChanged;

            LoadPlaylistCommand = new LoadPlaylistAsyncCommand(this, _playlistRepository, _metadataRepository, _playlistSettings);
            SavePlaylistCommand = new SavePlaylistAsyncCommand(this, _playlistRepository, _playlistSettings);
            AddItemsAsyncCommand = new AddItemsAsyncCommand(this, _metadataRepository, fileEnumerator, extensionProvider);
            RemoveItemsCommand = new RemoveItemsCommand(this);
            ClearPlaylistCommand = new ClearPlaylistCommand(this);
            GetPlayingItemIndexCommand = new GetPlayingItemIndexCommand(this);

            _eventService.AudioPlaybackStartedPreview += OnAudioPlaybackStartedPreview;
            _eventService.AudioPlaybackStoppedPreview += OnAudioPlaybackStoppedPreview;

            _eventService.RequestFirstTrackEvent += OnRequestFirstTrackEvent;
            _eventService.RequestNextTrackEvent += OnRequestNextTrackEvent;
            _eventService.RequestPreviousTrackEvent += OnRequestPreviousTrackEvent;
            _eventService.RequestRandomTrackEvent += OnRequestRandomTrackEvent;

            _debounceTimer = new Timer { Interval = 50, AutoReset = false };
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

        private void OnAudioPlaybackStoppedPreview()
        {
            if (_loadedItem is null)
                return;

            _loadedItem.IsPlaying = false;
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

            //_debounceTimer.Stop();
            //_callFlag = true;
            //_debounceTimer.Start();

            // uncomment this if _debounceTimer is not used:
            _audioProvider.LoadedAudioPath = _loadedItem is null
                ? String.Empty
                : _loadedItem.Path;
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

            //_debounceTimer.Stop();
            //_callFlag = true;
            //_debounceTimer.Start();

            // uncomment this if _debounceTimer is not used:
            _audioProvider.LoadedAudioPath = _loadedItem is null
                ? String.Empty
                : _loadedItem.Path;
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

            //_debounceTimer.Stop();
            //_callFlag = true;
            //_debounceTimer.Start();

            // uncomment this if _debounceTimer is not used:
            _audioProvider.LoadedAudioPath = _loadedItem is null
                ? String.Empty
                : _loadedItem.Path;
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

        /// <summary>
        ///     Moves MovedItem into TargetItem position.
        /// </summary>
        private void OnMovedItemChanged()
        {
            if (MovedItem == TargetItem)
                return;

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
                ? string.Empty
                : _loadedItem.Path;

            _callFlag = false;
        }

        /// <summary>
        ///     Clean up.
        /// </summary>
        public override void Dispose()
        {
            _eventService.AudioPlaybackStarted -= OnAudioPlaybackStartedPreview;
            _eventService.AudioPlaybackStopped -= OnAudioPlaybackStoppedPreview;
            _eventService.AudioPlaybackStoppedPreview -= OnAudioPlaybackStoppedPreview;
            _eventService.RequestFirstTrackEvent -= OnRequestFirstTrackEvent;
            _eventService.RequestNextTrackEvent -= OnRequestNextTrackEvent;
            _eventService.RequestPreviousTrackEvent -= OnRequestPreviousTrackEvent;
            _eventService.RequestRandomTrackEvent -= OnRequestRandomTrackEvent;

            base.Dispose();
        }
    }
}
