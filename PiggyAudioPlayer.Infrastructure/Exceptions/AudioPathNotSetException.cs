namespace PiggyAudioPlayer.Infrastructure.Exceptions
{
    public class AudioPathNotSetException : Exception
    {
        public AudioPathNotSetException(string message = "Audio path not set.")
            : base(message) { }

        public AudioPathNotSetException(string message, Exception inner)
            : base(message, inner) { }
    }
}