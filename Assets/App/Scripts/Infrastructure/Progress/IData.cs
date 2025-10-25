using System;
using R3;

namespace App.Scripts.Infrastructure.Progress
{
    public interface IData<T> : IDisposable
    {
        ReactiveProperty<T> Data { get; }
    }
}