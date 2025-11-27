using UnityEngine;

namespace Animals.Behaviours.Movement
{
    public class LinearMovementStrategy : BaseMovementStrategy
    {
        public override void Initialize(Rigidbody rigidbody, float speed)
        {
            base.Initialize(rigidbody, speed);
            TargetDirection = GetRandomDirection();
        }

        public override void FixedExecute(float fixedDeltaTime)
        {
            if (!IsActive || !Rigidbody)
            {
                return;
            }

            CheckAndCorrectBounds();

            var targetVelocity = TargetDirection * Speed;
            Rigidbody.velocity = new Vector3(targetVelocity.x, Rigidbody.velocity.y, targetVelocity.z);

            if (TargetDirection != Vector3.zero)
            {
                ApplyRotation(TargetDirection);
            }
        }
    }
}
