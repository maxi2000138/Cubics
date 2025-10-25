using System;
using JetBrains.Annotations;

namespace App.Scripts.Infrastructure.Progress
{
    [UsedImplicitly(ImplicitUseKindFlags.InstantiatedNoFixedConstructorSignature)]
    public sealed class ProgressService : IProgressService
    {
        void IProgressService.Init() { }
        void IDisposable.Dispose() { }
    }
}