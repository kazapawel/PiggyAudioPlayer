using PiggyAudioPlayer.Core.ViewModels.Communication;

namespace PiggyAudioPlayer.UnitTests
{
    public class AudioProviderStoreTests
    {
        [Fact]
        public void SetLoadedAduioPath_ShouldRaiseEvent()
        {
            var store = new AudioProviderStore();

            var raised = false;
            store.LoadedTrackChanged += () => raised = true;

            store.LoadedAudioPath = "test value";

            Assert.True(raised);
        }
    }
}
