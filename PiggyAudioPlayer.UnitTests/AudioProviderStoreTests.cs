using PiggyAudioPlayer.Core.Models;
using PiggyAudioPlayer.Core.ViewModels.Communication;

namespace PiggyAudioPlayer.UnitTests
{
    public class AudioProviderStoreTests
    {
        [Fact]
        public void SetLoadedAudioPath_ShouldRaiseLoadedTrackChangedEvent()
        {
            var store = new AudioFileStore();

            var raised = false;
            store.LoadedTrackChanged += () => raised = true;

            store.AudioFile = new AudioFile("test_path", "test_name");

            Assert.True(raised);
        }

        [Fact]
        public void EachAssignment_ShouldRaiseLoadedTrackChangedEvent()
        {
            var store = new AudioFileStore();

            var counter = 0;
            store.LoadedTrackChanged += () => counter++;

            store.AudioFile = new AudioFile("test_path", "test_name");
            store.AudioFile = new AudioFile("test_path", "test_name");
            store.AudioFile = new AudioFile("test_path2", "test_name2");
            
            Assert.Equal(3, counter);
        }

        [Fact]
        public void LoadedTrackChanged_EventIsRaisedAfterPropertyIsUpdated()
        {
            var store = new AudioFileStore();

            AudioFile audioFile = default;

            store.LoadedTrackChanged += () =>
            {
                audioFile = store.AudioFile;
            };

            store.AudioFile = new AudioFile("test_path", "test_name");

            Assert.Equal(store.AudioFile, audioFile);
        }
    }
}
