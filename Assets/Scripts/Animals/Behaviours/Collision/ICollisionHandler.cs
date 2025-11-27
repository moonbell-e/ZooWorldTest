using Animals.Base;

namespace Animals.Behaviours.Collision
{
    public interface ICollisionHandler
    {
        void HandleCollision(IAnimal currentAnimal, IAnimal targetAnimal);
    }
}
