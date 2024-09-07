namespace PiggyAudioPlayer.Desktop.Wpf.Models.Serializer
{
    public interface ISerializer<T>
    {
        void Serialize(T item);
        T Deserialize();
    }
}
