using PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class PlaylistViewModel : ViewModelBase
    {
        private readonly PlaylistService _playlistService;

        /// <summary>
        ///     Currently selected playlist (there will be many tabs with playlists).
        /// </summary>
        public ObservableCollection<PlaylistItemViewModel> PlaylistItems { get; set; }

        /// <summary>
        ///     Highlighted item in currently selected playlist.
        /// </summary>
        public PlaylistItemViewModel SelectedItem { get; set; }

        public ICommand DoubleClickCommand { get; set; }
        

        /// <summary>
        ///     Default constructor.
        /// </summary>
        public PlaylistViewModel(PlaylistService playlistService)
        {
            _playlistService = playlistService;
            DoubleClickCommand = new DoubleClickCommand();

            LoadItems();
        }

        private void LoadItems()
        {
            PlaylistItems = new ObservableCollection<PlaylistItemViewModel>();
            foreach (var item in _playlistService.GetPlaylistItems())
            {
                PlaylistItems.Add(new PlaylistItemViewModel(item));
            }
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
