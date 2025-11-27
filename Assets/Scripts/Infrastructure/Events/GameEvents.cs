using Animals.Base;

namespace Infrastructure.Events
{
    public class AnimalDiedEvent
    {
        public AnimalType AnimalType { get; }
        
        public AnimalDiedEvent(IAnimal animal)
        {
            AnimalType = animal.Type;
        }
    }
    
    public class AnimalEatenEvent
    {
        public IAnimal Predator { get; }

        public AnimalEatenEvent(IAnimal predator)
        {
            Predator = predator;
        }
    }
}
