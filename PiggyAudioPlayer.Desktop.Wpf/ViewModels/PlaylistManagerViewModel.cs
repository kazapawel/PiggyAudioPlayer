using PiggyAudioPlayer.Desktop.Wpf.Commands;
using PiggyAudioPlayer.Desktop.Wpf.Models;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using System.Collections.ObjectModel;
using System.Reflection.Metadata.Ecma335;
using System.Windows.Input;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class PlaylistManagerViewModel : ViewModelBase
    {
        private readonly PlaylistRepositoryTest _playlistRepository;
        private readonly LoadedAudioStore _loadedAudioService;
        private readonly AudioPlayerEventService _audioPlayerEventService;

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

        public ICommand GoNextCommand { get; set; }
        public ICommand GoPreviousCommand { get; set; }

        /// <summary>
        ///     Default constructor.
        /// </summary>
        public PlaylistManagerViewModel(
            PlaylistRepositoryTest playlistRepository,
            LoadedAudioStore loadedAudioStore,
            AudioPlayerEventService audioPlayerEventService
        )
        {
            // TO DO: probably this viewmodel wont need these references
            _playlistRepository = playlistRepository;
            _loadedAudioService = loadedAudioStore;
            _audioPlayerEventService = audioPlayerEventService;

            _audioPlayerEventService.RequestAudio += OnRequestAudio;
            _audioPlayerEventService.AudioPlayed += OnAudioPlayed;
            _audioPlayerEventService.AudioStopped += OnAudioStopped;

            GoNextCommand = new GoNextCommand(this, _loadedAudioService);
            GoPreviousCommand = new GoPreviousCommand(this, _loadedAudioService);

            AddItemsToPlaylist();
        }

        private void OnRequestAudio()
        {
            SetFirstTrackAsLoaded();
        }

        private void OnAudioPlayed()
        {
            LoadedItem.IsPlaying = true;
        }

        private void OnAudioStopped()
        {
            LoadedItem.IsPlaying = false;
        }



        // TO DO: probably these methods should be in commands or service 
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

        public void SetRandomItem()
        {
            
        }



        // this also will be in opening command
        private void AddItemsToPlaylist()
        {
            CurrentPlaylist = new ObservableCollection<PlaylistItemViewModel>();
            foreach(var item in _playlistRepository.GetAllTracks())
            {
                CurrentPlaylist.Add(new PlaylistItemViewModel(item));
            }
        }

        // TO DO: this should be command on opening application maybe
        private void SetFirstTrackAsLoaded()
        {
            if (CurrentPlaylist.Any())
            {
                LoadedItem = CurrentPlaylist.First();
                _loadedAudioService.AudioPath = LoadedItem.Path; // this will be in command on window loaded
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

        public override void Dispose()
        {
            _audioPlayerEventService.RequestAudio -= OnRequestAudio;
            _audioPlayerEventService.AudioPlayed -= OnAudioPlayed;
            _audioPlayerEventService.AudioStopped -= OnAudioStopped;

            base.Dispose();
        }
    }
}
