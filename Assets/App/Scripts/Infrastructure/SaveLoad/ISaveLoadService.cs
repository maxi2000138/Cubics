namespace App.Scripts.Infrastructure.SaveLoad
{
    public interface ISaveLoadService
    {
        void Save<T>(T data, string key);
        T Load<T>(string key);
    }
}