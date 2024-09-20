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
        private readonly AudioProviderStore _loadedTrackStore;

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
            AudioProviderStore loadedTrackStore
        )
        {
            _playlistService = playlistService;
            _audioPlayerService = audioPlayerService;
            _eventService = eventService;
            _loadedTrackStore = loadedTrackStore;

            PlaylistItems = new ObservableCollection<PlaylistItemViewModel>();
            LoadItemsCommand = new LoadItemsCommand(this, _playlistService, _loadedTrackStore);
            DoubleClickCommand = new DoubleClickCommand(this, _audioPlayerService);


            _audioPlayerService.AudioPlaybackStopped += OnAudioPlaybackStopped;
            _audioPlayerService.AudioPlaybackStarted += OnAudioPlaybackStarted;

            _eventService.RequestNextTrackEvent += OnRequestNextTrackEvent;
        }

        private void OnRequestNextTrackEvent()
        {
            _loadedTrackStore.LoadedTrackChangedPublish();
            //_playlistService.LoadTrackEventPublish();
        }


        private void OnAudioPlaybackStopped()
        {
            //MessageBox.Show("PlaylistViewModel: OnAudioPlaybackStopped");
            //LoadedItem.IsPlaying = false;
        }

        private void OnAudioPlaybackStarted()
        {
            //MessageBox.Show("PlaylistViewModel: OnAudioPlaybackStarted");
            //LoadedItem.IsPlaying = false;
        }

        public override void Dispose()
        {
            _audioPlayerService.AudioPlaybackStopped -= OnAudioPlaybackStopped;
            _audioPlayerService.AudioPlaybackStarted += OnAudioPlaybackStarted;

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
