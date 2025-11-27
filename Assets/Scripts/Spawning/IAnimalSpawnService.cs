using System;
using System.Collections.Generic;
using Data;

namespace Spawning
{
    public interface IAnimalSpawnService : IDisposable
    {
        void Initialize(List<AnimalData> availableAnimals);
        void StartSpawning();
        void StopSpawning();
    }
}
