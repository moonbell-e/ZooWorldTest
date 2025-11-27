using System;
using System.Collections.Generic;
using Animals.Behaviours.Movement;
using Data;
using Infrastructure.Services;

namespace Animals.Factory
{
    public class MovementStrategyFactory : IMovementStrategyFactory
    {
        private readonly Dictionary<Type, Func<AnimalData, IMovementStrategy>> _strategyCreators;
        private readonly IBoundsCheckService _boundsService;

        public MovementStrategyFactory(IBoundsCheckService boundsService)
        {
            _boundsService = boundsService;
            _strategyCreators = new Dictionary<Type, Func<AnimalData, IMovementStrategy>>
            {
                { typeof(JumpingAnimalData), data => CreateJumpingStrategy((JumpingAnimalData)data) },
                { typeof(AnimalData), _ => new LinearMovementStrategy() },
                { typeof(RandomAnimalData), data => CreateRandomStrategy((RandomAnimalData)data) }
            };
        }

        public IMovementStrategy Create(AnimalData data)
        {
            var dataType = data.GetType();
            
            if (_strategyCreators.TryGetValue(dataType, out var creator))
            {
                var strategy = creator(data);
                if (strategy is BaseMovementStrategy baseStrategy)
                {
                    baseStrategy.SetBoundsService(_boundsService);
                }
                return strategy;
            }

            var defaultStrategy = new LinearMovementStrategy();
            defaultStrategy.SetBoundsService(_boundsService);
            return defaultStrategy;
        }

        private IMovementStrategy CreateJumpingStrategy(JumpingAnimalData data)
        {
            return new JumpMovementStrategy(
                data.jumpInterval, 
                data.jumpDistance, 
                data.jumpHeight, 
                data.jumpHeightMultiplier,
                data.jumpForceMultiplier,
                data.groundVelocityThreshold,
                data.groundHeightThreshold);
        }

        private IMovementStrategy CreateRandomStrategy(RandomAnimalData data)
        {
            return new RandomMovementStrategy(data.directionChangeInterval);
        }
    }
}
