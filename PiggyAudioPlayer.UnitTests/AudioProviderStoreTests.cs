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

            store.LoadedAudioPath = "test value";

            Assert.True(raised);
        }

        [Fact]
        public void EachAssignment_ShouldRaiseLoadedTrackChangedEvent()
        {
            var store = new AudioFileStore();

            var counter = 0;
            store.LoadedTrackChanged += () => counter++;

            store.LoadedAudioPath = "test value";
            store.LoadedAudioPath = "test value";
            store.LoadedAudioPath = "test value2";

            Assert.Equal(3, counter);
        }

        [Fact]
        public void LoadedTrackChanged_EventIsRaisedAfterPathIsUpdated()
        {
            var store = new AudioFileStore();

            string testPath = null;

            store.LoadedTrackChanged += () =>
            {
                testPath = store.LoadedAudioPath;
            };

            store.LoadedAudioPath = "hello there";

            Assert.Equal("hello there", testPath);
        }
    }
}
