using TagLib;

namespace PiggyAudioPlayer.Desktop.Wpf.Models
{
    public class tesPlaylistRepository
    {
        
        
        public IEnumerable<AudioFileDto> GetAllTracks()
        {
            return GetFromFile().Select(CreateAudioFileDto);
        }


        private AudioFileDto CreateAudioFileDto(KeyValuePair<int, string> item)
        {
            string errorMessage;
            string exceptionName;
            bool IsCorrupted;
            File tags;

            // creates TagLib instance
            try
            {
                tags = File.Create(item.Value);
            }
            catch (Exception e)
            {
                // for user to be able to see info about file corruption
                errorMessage = e.Message;
                exceptionName = e.GetType().FullName;
                IsCorrupted = true;
            }

            var audioFileDto = new AudioFileDto
            {
                Id = item.Key,
                Title = tags is null ? Name : tags.Tag.Title ?? Name;
                Artist = tags is null ? exceptionName : tags.Tag.Performers.Length > 0 ? tags.Tag.Performers[0] : string.Empty;
                Album = tags is null ? string.Empty : tags.Tag.Album;
                Duration = tags is null ? new TimeSpan(0) : tags.Properties.Duration;
                Description = tags is null ? errorMessage : tags.Properties.Description;
                AudioChannels = tags is null ? 0 : tags.Properties.AudioChannels;
                AudioSampleRate = tags is null ? 0 : tags.Properties.AudioSampleRate;
                BitsPerSample = tags is null ? 0 : tags.Properties.BitsPerSample == 0 ? tags.Properties.AudioBitrate : tags.Properties.BitsPerSample;
            }
        }


        private Dictionary<int, string> GetFromFile()
        {
            var dict = new Dictionary<int, string>
            {
                {1, "C:/mos.mp3" },
                {2,"C:/Do De Te.mp3" },
                {3,"C:/Blu Mar Ten.mp3" },
                {4,"" },
            };

            return dict;
        }
    }
}
