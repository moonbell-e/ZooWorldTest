using UnityEngine;

namespace Animals.Behaviours.Movement
{
    public class RandomMovementStrategy : BaseMovementStrategy
    {
        private readonly float _directionChangeInterval;
        private float _directionChangeTimer;

        public RandomMovementStrategy(float directionChangeInterval = 2f)
        {
            _directionChangeInterval = directionChangeInterval;
        }

        public override void Initialize(Rigidbody rigidbody, float speed)
        {
            base.Initialize(rigidbody, speed);
            TargetDirection = GetRandomDirection();
            _directionChangeTimer = _directionChangeInterval;
        }

        public override void FixedExecute(float fixedDeltaTime)
        {
            if (!IsActive || !Rigidbody)
            {
                return;
            }

            CheckAndCorrectBounds();

            _directionChangeTimer -= fixedDeltaTime;
            if (_directionChangeTimer <= 0f)
            {
                TargetDirection = GetRandomDirection();
                _directionChangeTimer = _directionChangeInterval;
            }

            var targetVelocity = TargetDirection * Speed;
            Rigidbody.velocity = new Vector3(targetVelocity.x, Rigidbody.velocity.y, targetVelocity.z);

            if (TargetDirection != Vector3.zero)
            {
                ApplyRotation(TargetDirection);
            }
        }
    }
}
