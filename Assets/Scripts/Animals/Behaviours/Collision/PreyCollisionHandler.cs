using Animals.Base;
using Infrastructure.Events;

namespace Animals.Behaviours.Collision
{
    public class PreyCollisionHandler : ICollisionHandler
    {
        private readonly IEventBus _eventBus;

        public PreyCollisionHandler(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        public void HandleCollision(IAnimal currentAnimal, IAnimal targetAnimal)
        {
            if (currentAnimal.IsDead || targetAnimal.IsDead)
            {
                return;
            }
            
            if (targetAnimal.Type == AnimalType.Predator)
            {
                currentAnimal.OnEaten();
                _eventBus.Publish(new AnimalEatenEvent(targetAnimal));
                _eventBus.Publish(new AnimalDiedEvent(currentAnimal));
            }
        }
    }
}
