using System;
using System.Collections.Generic;
using Animals.Base;
using Animals.Behaviours.Collision;
using Infrastructure.Events;

namespace Animals.Factory
{
    public class CollisionHandlerFactory : ICollisionHandlerFactory
    {
        private readonly IEventBus _eventBus;
        private readonly Dictionary<AnimalType, Func<ICollisionHandler>> _handlerCreators;

        public CollisionHandlerFactory(IEventBus eventBus, CollisionConfig config)
        {
            _eventBus = eventBus;
            _handlerCreators = new Dictionary<AnimalType, Func<ICollisionHandler>>
            {
                { AnimalType.Prey, () => new PreyCollisionHandler(_eventBus) },
                { AnimalType.Predator, () => new PredatorCollisionHandler(_eventBus, config) }
            };
        }

        public ICollisionHandler Create(AnimalType type)
        {
            if (_handlerCreators.TryGetValue(type, out var creator))
            {
                return creator();
            }

            return new PreyCollisionHandler(_eventBus);
        }
    }
}
