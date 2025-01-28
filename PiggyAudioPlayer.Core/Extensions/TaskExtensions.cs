namespace PiggyAudioPlayer.Core.Extensions
{
    public static class TaskExtensions
    {
        /// <summary>
        ///     This is used instead of async void.
        /// </summary>
        public async static void Await(this Task task)
        {
            try
            {
            await task;

            }
            catch (Exception e)
            {

                throw;
            }
        }
    }
}
