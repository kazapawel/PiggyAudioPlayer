using PiggyAudioPlayer.Core.Models;

namespace PiggyAudioPlayer.Core.Abstractions;
public interface IAudioFileService
{
    List<AudioFileResult> GetAudioFiles(IEnumerable<string> paths);
}