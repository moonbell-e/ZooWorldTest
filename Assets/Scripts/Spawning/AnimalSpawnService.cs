using System.Collections.Generic;
using UnityEngine;
using Animals.Factory;
using Data;
using Infrastructure;
using Infrastructure.Services;

namespace Spawning
{
    public class AnimalSpawnService : IAnimalSpawnService
    {
        private readonly IAnimalFactory _animalFactory;
        private readonly ISpawnScheduler _scheduler;
        private readonly ISpawnPositionStrategy _positionStrategy;
        private readonly AnimalUpdateHub _updateHub;
        private readonly GameConfig _config;
        private List<AnimalData> _availableAnimals;

        public AnimalSpawnService(
            IAnimalFactory animalFactory,
            ISpawnScheduler scheduler,
            ISpawnPositionStrategy positionStrategy,
            AnimalUpdateHub updateHub,
            GameConfig config)
        {
            _animalFactory = animalFactory;
            _scheduler = scheduler;
            _positionStrategy = positionStrategy;
            _updateHub = updateHub;
            _config = config;
        }

        public void Initialize(List<AnimalData> availableAnimals)
        {
            _availableAnimals = new List<AnimalData>(availableAnimals);
        }

        public void StartSpawning()
        {
            _scheduler.StartScheduling(SpawnRandomAnimal);
        }

        public void StopSpawning()
        {
            _scheduler.StopScheduling();
        }

        private void SpawnRandomAnimal()
        {
            if (_availableAnimals == null || _availableAnimals.Count == 0)
            {
                return;
            }

            if (_updateHub.ActiveCount >= _config.MaxAnimalsTotal)
            {
                return;
            }

            var randomAnimalData = _availableAnimals[Random.Range(0, _availableAnimals.Count)];
            var spawnPosition = _positionStrategy.GetSpawnPosition();

            _animalFactory.Create(randomAnimalData, spawnPosition);
        }

        public void Dispose()
        {
            StopSpawning();
        }
    }
}
