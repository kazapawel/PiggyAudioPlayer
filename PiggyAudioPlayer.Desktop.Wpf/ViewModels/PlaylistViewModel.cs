using PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class PlaylistViewModel : ViewModelBase
    {
        #region PrivateFields

        private readonly PlaylistService _playlistService;
        private readonly AudioPlayerService _audioPlayerService;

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
            AudioPlayerService audioPlayerService
        )
        {
            _playlistService = playlistService;
            _audioPlayerService = audioPlayerService;
            
            PlaylistItems = new ObservableCollection<PlaylistItemViewModel>();
            LoadItemsCommand = new LoadItemsCommand(this, _playlistService);
            DoubleClickCommand = new DoubleClickCommand(_audioPlayerService);
        }

        // TO DO: this should be command on opening application maybe
        private void SetFirstTrackAsLoaded()
        {
            //if (CurrentPlaylist.Any())
            //{
            //    LoadedItem = CurrentPlaylist.First();
            //    _loadedAudioService.AudioPath = LoadedItem.Path; // this will be in command on window loaded
            //}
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
