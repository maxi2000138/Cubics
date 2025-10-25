using System;

namespace App.Scripts.Infrastructure.Progress
{
    public interface IProgressService : IDisposable
    {
        void Init();
    }
}