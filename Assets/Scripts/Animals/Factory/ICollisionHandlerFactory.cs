using Animals.Base;
using Animals.Behaviours.Collision;

namespace Animals.Factory
{
    public interface ICollisionHandlerFactory
    {
        ICollisionHandler Create(AnimalType type);
    }
}
