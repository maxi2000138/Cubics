using App.Scripts.Infrastructure.Progress;

namespace App.Scripts.Infrastructure.SaveLoad
{
    public interface ISaveLoad<T> : IData<T>
    {
        void Save(T data);
        T Load();
    }
}