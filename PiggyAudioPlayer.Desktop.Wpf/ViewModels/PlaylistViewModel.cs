using System.Collections.ObjectModel;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class PlaylistViewModel : ViewModelBase
    {
        public ObservableCollection<PlaylistItemViewModel> Playlist { get; set; }
        public PlaylistItemViewModel SelectedItem { get; set; }
        
        

        public PlaylistViewModel()
        {
            // for now:
            Playlist =
            [
                new PlaylistItemViewModel
                {
                    Path = "C:/mos.mp3\"",
                },
                new PlaylistItemViewModel
                {
                    Path = "C:/Do De Te.mp3",
                },
                new PlaylistItemViewModel
                {
                    Path = "C:/Blu Mar Ten.mp3",
                },
            ];
        }

        public PlaylistItemViewModel GoNextTrack()
        {
            return new PlaylistItemViewModel
            {
                Path = "C:/mos.mp3",
            };
        }

        public PlaylistItemViewModel GoPreviousTrack()
        {
            return new PlaylistItemViewModel
            {
                Path = "C:/Do De Te.mp3",
            };
        }

        public PlaylistItemViewModel GoRandomTrack()
        {
            return new PlaylistItemViewModel
            {
                Path = "C:/Blu Mar Ten.mp3",
            };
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
