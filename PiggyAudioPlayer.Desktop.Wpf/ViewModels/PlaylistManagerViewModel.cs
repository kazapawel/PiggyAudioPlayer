using PiggyAudioPlayer.Desktop.Wpf.Commands;
using PiggyAudioPlayer.Desktop.Wpf.Models;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class PlaylistManagerViewModel : ViewModelBase
    {
        private readonly PlaylistRepositoryTest _playlistRepository;
        private readonly LoadedAudioStore _loadedAudioStore;
        
        /// <summary>
        ///     Currently selected playlist (there will be many tabs with playlists).
        /// </summary>
        public ObservableCollection<PlaylistItemViewModel> CurrentPlaylist { get; set; }

        /// <summary>
        ///     Highlighted item in currently selected playlist.
        /// </summary>
        public PlaylistItemViewModel CurrentPlaylistSelectedItem { get; set; }

        /// <summary>
        ///     Item selected from all tracks from all playlists.
        /// </summary>
        public PlaylistItemViewModel LoadedItem { get; set; }

        /// <summary>
        ///     Flag that indicates loop state.
        /// </summary>
        public bool LoopOn { get; set; }

        /// <summary>
        ///     Flag that indicates random play state.
        /// </summary>
        public bool ShuffleOn { get; set; }

        public ICommand GoNextCommand => new GoNextCommand(this, _loadedAudioStore);
        public ICommand GoPreviousCommand => new GoPreviousCommand(null);

        /// <summary>
        ///     Default constructor.
        /// </summary>
        public PlaylistManagerViewModel(
            PlaylistRepositoryTest playlistRepository,
            LoadedAudioStore loadedAudioStore
        )
        {
            _playlistRepository = playlistRepository;
            _loadedAudioStore = loadedAudioStore;

            AddItemsToPlaylist();
        }






        // TO DO: should these methods be here or in commands?
        public void SetNextItem()
        {
            var nextIndex = CurrentPlaylist.IndexOf(LoadedItem) + 1;
            LoadedItem = nextIndex < CurrentPlaylist.Count
                ? CurrentPlaylist[nextIndex]
                : null;
        }

        public void SetPreviousItem()
        {
            var nextIndex = CurrentPlaylist.IndexOf(LoadedItem) - 1;
            LoadedItem = nextIndex >= 0
                ? CurrentPlaylist[nextIndex]
                : null;
        }

        public PlaylistItemViewModel SetRandomItem()
        {
            return null;
        }

        private void AddItemsToPlaylist()
        {
            CurrentPlaylist = new ObservableCollection<PlaylistItemViewModel>();
            foreach(var item in _playlistRepository.GetAllTracks())
            {
                CurrentPlaylist.Add(new PlaylistItemViewModel(item));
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
