namespace App.Scripts.Libs.Systems
{
    public interface ISystem
    {
        void Init();
        void Tick(float deltaTime);
        void Cleanup();
    }
}