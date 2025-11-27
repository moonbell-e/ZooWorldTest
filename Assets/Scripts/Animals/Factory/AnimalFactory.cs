using Animals.Base;
using Animals.Behaviours.States;
using Animals.Components;
using UnityEngine;
using Data;
using Infrastructure.Services;

namespace Animals.Factory
{
    public class AnimalFactory : IAnimalFactory
    {
        private readonly IBoundsCheckService _boundsCheckService;
        private readonly IMovementStrategyFactory _movementStrategyFactory;
        private readonly ICollisionHandlerFactory _collisionHandlerFactory;
        private readonly StateConfig _stateConfig;
        private readonly IStateMachineFactory _stateMachineFactory;
        private readonly AnimalUpdateHub _updateHub;
        private IAnimalPoolService _poolService;

        public AnimalFactory(IBoundsCheckService boundsCheckService,
            IMovementStrategyFactory movementStrategyFactory,
            ICollisionHandlerFactory collisionHandlerFactory,
            StateConfig stateConfig,
            IStateMachineFactory stateMachineFactory,
            AnimalUpdateHub updateHub)
        {
            _boundsCheckService = boundsCheckService;
            _movementStrategyFactory = movementStrategyFactory;
            _collisionHandlerFactory = collisionHandlerFactory;
            _stateConfig = stateConfig;
            _stateMachineFactory = stateMachineFactory;
            _updateHub = updateHub;
        }

        public void SetPoolService(IAnimalPoolService poolService)
        {
            _poolService = poolService;
        }

        public IAnimal Create(AnimalData data, Vector3 position)
        {
            if (_poolService != null)
            {
                return _poolService.Get(data, position);
            }

            var animal = CreateInstance(data, position);
            animal.Initialize();
            return animal;
        }

        public IAnimal CreateInstance(AnimalData data, Vector3 position)
        {
            var instance = Object.Instantiate(data.prefab, position, Quaternion.identity);

            var animalView = instance.GetComponent<AnimalView>();
            
            var movementStrategy = _movementStrategyFactory.Create(data);
            var collisionHandler = _collisionHandlerFactory.Create(data.animalType);
            var physics = animalView.GetComponent<AnimalPhysicsComponent>();
            var visual = animalView.GetComponent<AnimalVisualComponent>();
            
            var stateMachine = _stateMachineFactory.Create(movementStrategy, _stateConfig, physics, visual);
            
            var controller = new AnimalController(
                data,
                animalView,
                movementStrategy,
                collisionHandler,
                _poolService,
                _stateConfig,
                stateMachine);

            _updateHub.Register(controller);
            
            return controller;
        }
    }
}
