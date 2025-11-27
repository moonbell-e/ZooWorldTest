using System;

namespace Spawning
{
    public interface ISpawnScheduler
    {
        void StartScheduling(Action onSpawnRequested);
        void StopScheduling();
    }
}
