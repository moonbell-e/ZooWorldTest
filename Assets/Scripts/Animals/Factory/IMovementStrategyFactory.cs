using Animals.Behaviours.Movement;
using Data;

namespace Animals.Factory
{
    public interface IMovementStrategyFactory
    {
        IMovementStrategy Create(AnimalData data);
    }
}
