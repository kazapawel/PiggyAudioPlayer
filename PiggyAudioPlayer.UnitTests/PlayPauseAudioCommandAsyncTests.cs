using Moq;
using PiggyAudioPlayer.Core.Commands.AudioPlayerCommands;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiggyAudioPlayer.UnitTests
{
    public class PlayPauseAudioCommandAsyncTests
    {
        public void ExecuteAsync_StateChange()
        {
            var audioPlayerViewModel = new Mock<AudioPlayerViewModel>();
            var audioPlayerService = new Mock<IAudioPlayerService>();
            

            //audioPlayerViewModel.AudioPlayerState = 
            //var command = new Mock<PlayPauseAudioCommandAsync>(
            //    audioPlayerViewModel, audioPlayerService
            //);
            


            //var command = new PlayPauseAudioCommandAsync(
                
            //    );
        }
    }
}
