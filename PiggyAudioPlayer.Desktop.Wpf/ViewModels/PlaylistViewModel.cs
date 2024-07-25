using PiggyAudioPlayer.Desktop.Wpf.Models;
using System.Collections.ObjectModel;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class PlaylistViewModel : ViewModelBase
    {
        private readonly PlaylistRepositoryTest _playlistRepository;
        
        /// <summary>
        ///     Currently selected playlist (there will be many tabs with playlists)
        /// </summary>
        public ObservableCollection<PlaylistItemViewModel> Playlist { get; set; }

        /// <summary>
        ///     Highlited item in currently selected playlist.
        /// </summary>
        public PlaylistItemViewModel CurrentPlaylistSelectedItem { get; set; }

        /// <summary>
        ///     
        /// </summary>
        public PlaylistItemViewModel LoadedItem { get; set; }
        
        /// <summary>
        ///     Default constructor.
        /// </summary>
        public PlaylistViewModel(PlaylistRepositoryTest playlistRepository)
        {
            _playlistRepository = playlistRepository;
            AddItemsToPlaylist();
        }

        public void SetNextItem()
        {
            var nextIndex = Playlist.IndexOf(LoadedItem) + 1;
            LoadedItem = nextIndex < Playlist.Count
                ? Playlist[nextIndex]
                : null;
        }

        public void SetPreviousItem()
        {
            var nextIndex = Playlist.IndexOf(LoadedItem) - 1;
            LoadedItem = nextIndex >= 0
                ? Playlist[nextIndex]
                : null;
        }

        public PlaylistItemViewModel SetRandomItem()
        {
            return null;
        }


        private void AddItemsToPlaylist()
        {
            Playlist = new ObservableCollection<PlaylistItemViewModel>();
            foreach(var item in _playlistRepository.GetAllTracks())
            {
                Playlist.Add(new PlaylistItemViewModel(item));
            }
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
