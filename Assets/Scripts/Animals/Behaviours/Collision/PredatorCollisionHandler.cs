using Animals.Base;
using Infrastructure.Events;
using UnityEngine;

namespace Animals.Behaviours.Collision
{
    public class PredatorCollisionHandler : ICollisionHandler
    {
        private readonly IEventBus _eventBus;
        private readonly CollisionConfig _config;

        public PredatorCollisionHandler(IEventBus eventBus, CollisionConfig config)
        {
            _eventBus = eventBus;
            _config = config;
        }

        public void HandleCollision(IAnimal currentAnimal, IAnimal targetAnimal)
        {
            if (currentAnimal.IsDead || targetAnimal.IsDead)
            {
                return;
            }

            switch (targetAnimal.Type)
            {
                case AnimalType.Prey:
                    ProcessEaten(targetAnimal, currentAnimal);
                    break;
                case AnimalType.Predator:
                {
                    var selfSurvives = Random.value < _config.PredatorSurvivalChance;
                
                    if (selfSurvives)
                    {
                        ProcessEaten(targetAnimal, currentAnimal);
                    }
                    else
                    {
                        ProcessEaten(currentAnimal, targetAnimal);
                    }
                    break;
                }
            }
        }

        private void ProcessEaten(IAnimal victim, IAnimal killer)
        {
            victim.OnEaten();
            _eventBus.Publish(new AnimalEatenEvent(killer));
            _eventBus.Publish(new AnimalDiedEvent(victim));
        }
    }
}
