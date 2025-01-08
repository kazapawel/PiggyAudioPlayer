using PiggyAudioPlayer.Core.Commands.PlaylistCommands;
using PiggyAudioPlayer.Core.Models.AudioFileMetadata;
using PiggyAudioPlayer.Core.Models.Playlist;
using PiggyAudioPlayer.Core.ViewModels.Base;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;
using PiggyAudioPlayer.Core.ViewModels.Services;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Timers;
using System.Windows.Input;
using Timer = System.Timers.Timer;

namespace PiggyAudioPlayer.Core.ViewModels
{
    public class PlaylistViewModel : ViewModelBase
    {
        #region PrivateFields

        private readonly IPlaylistRepository _playlistRepository;
        private readonly IAudioFileMetadataRepository _metadataRepository;
        private readonly AudioPlayerService _audioPlayerService;
        private readonly AudioPlayerExtendedEventService _eventService;
        private readonly AudioProviderStore _audioProvider;
        private readonly IPlaylistSettingsProvider _playlistSettings;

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

        #endregion
        #region Commands

        public ICommand LoadPlaylistCommand { get; set; }
        public ICommand RemoveItemsCommand { get; set; }
        public ICommand ClearPlaylistCommand { get; set; }
        public ICommand SavePlaylistCommand { get; set; }
        public ICommand AddItemsAsyncCommand { get; set; }

        #endregion

        /// <summary>
        ///     Default constructor.
        /// </summary>
        public PlaylistViewModel(
            IPlaylistRepository playlistRepository,
            IAudioFileMetadataRepository metadataRepository,
            AudioPlayerService audioPlayerService,
            AudioPlayerExtendedEventService eventService,
            AudioProviderStore audioProvider,
            IPlaylistSettingsProvider playlistSettings

        )
        {
            _playlistRepository = playlistRepository;
            _metadataRepository = metadataRepository;
            _audioPlayerService = audioPlayerService;
            _eventService = eventService;
            _audioProvider = audioProvider;
            _playlistSettings = playlistSettings;

            _random = new Random();

            PlaylistItems = [];
            PlaylistItems.CollectionChanged += OnPlaylistItemsChanged;

            LoadPlaylistCommand = new LoadPlaylistAsyncCommand(this, _playlistRepository, _metadataRepository, _playlistSettings);
            SavePlaylistCommand = new SavePlaylistAsyncCommand(this, _playlistRepository, _playlistSettings);
            AddItemsAsyncCommand = new AddItemsAsyncCommand(this, _metadataRepository);
            RemoveItemsCommand = new RemoveItemsCommand(this);
            ClearPlaylistCommand = new ClearPlaylistCommand(this);

            _audioPlayerService.AudioPlaybackStartedPreview += OnAudioPlaybackStartedPreview;
            _audioPlayerService.AudioPlaybackStoppedPreview += OnAudioPlaybackStoppedPreview;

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
        ///     Moves MovedItem into TargetItem position
        /// </summary>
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
                ? string.Empty
                : _loadedItem.Path;

            _callFlag = false;
        }

        /// <summary>
        ///     Clean up.
        /// </summary>
        public override void Dispose()
        {
            _audioPlayerService.AudioPlaybackStarted -= OnAudioPlaybackStartedPreview;
            _audioPlayerService.AudioPlaybackStopped -= OnAudioPlaybackStoppedPreview;
            _audioPlayerService.AudioPlaybackStoppedPreview -= OnAudioPlaybackStoppedPreview;

            _eventService.RequestFirstTrackEvent -= OnRequestFirstTrackEvent;
            _eventService.RequestNextTrackEvent -= OnRequestNextTrackEvent;
            _eventService.RequestPreviousTrackEvent -= OnRequestPreviousTrackEvent;
            _eventService.RequestRandomTrackEvent -= OnRequestRandomTrackEvent;

            base.Dispose();
        }
    }
}
