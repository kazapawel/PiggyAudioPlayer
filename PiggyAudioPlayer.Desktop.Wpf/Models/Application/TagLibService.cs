using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PiggyAudioPlayer.Desktop.Wpf.Models.Domain;
using TagLib;

namespace PiggyAudioPlayer.Desktop.Wpf.Models.Application
{
    static class TagLibService
    {
        // quick and dirty...
        public static AudioFile CreateAudioFileDto(int id, string path)
        {
            string errorMessage = null;
            string exceptionName = null;
            var isCorrupted = false;
            File tags = null;

            var fileName = System.IO.Path.GetFileName(path);

            // creates TagLib instance
            try
            {
                tags = File.Create(path);
            }
            catch (Exception e)
            {
                // info about file corruption
                errorMessage = e.Message;
                exceptionName = e.GetType().FullName;
                isCorrupted = true;
            }

            // TO DO: throw IsCorruptedException with error message and then add them to viewmodel
            // TO DO: not like this...
            var audioFile = new AudioFile(
                id: id,
                path: path,
                fileName: fileName,
                isCorrupted: isCorrupted,
                title: tags?.Tag.Title,
                artist: tags?.Tag.Performers.Length > 0 ? tags?.Tag.Performers[0] : null,
                album: tags?.Tag.Album,
                duration: tags != null ? tags.Properties.Duration : TimeSpan.Zero,
                description: tags?.Properties.Description,
                audioChannels: tags != null ? tags.Properties.AudioChannels : 0,
                audioSampleRate: tags != null ? tags.Properties.AudioSampleRate : 0,
                bitsPerSample: tags != null ? tags.Properties.BitsPerSample == 0 ? tags.Properties.AudioBitrate : tags.Properties.BitsPerSample : 0,
                errorMessage: errorMessage,
                exceptionName: exceptionName
            );

            return audioFile;
        }
    }
}
