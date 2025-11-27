using UnityEngine;

namespace Animals.Behaviours.Movement
{
    public interface IMovementStrategy
    {
        void Initialize(Rigidbody rigidbody, float speed);
        void FixedExecute(float fixedDeltaTime);
        void Stop();
    }
}
