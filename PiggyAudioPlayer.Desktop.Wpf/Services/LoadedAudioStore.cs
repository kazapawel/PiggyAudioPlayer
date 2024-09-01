namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class LoadedAudioStore
    {
        private string _audioPath = "C:/Do De Te.mp3";
        public string AudioPath
        {
            get => _audioPath;
            set
            {
                if (_audioPath == value)
                    return;

                _audioPath = value;
                AudioLoaded?.Invoke();
            }
        }

        public event Action AudioLoaded;


        // for now use Audio Path, in future maybe whole audio dto will be needed
        //private AudioFileDto _loadedAudio;
        //public AudioFileDto LoadedAudio
        //{
        //    get => _loadedAudio;
        //    set
        //    {
        //        if (_loadedAudio == value)
        //            return;

        //        _loadedAudio = value;
        //        AudioLoaded?.Invoke();
        //    }
        //}

    }
}
