using Infrastructure.Services;
using UnityEngine;

namespace Animals.Behaviours.Movement
{
    public abstract class BaseMovementStrategy : IMovementStrategy
    {
        protected Rigidbody Rigidbody;
        protected float Speed;
        protected Vector3 TargetDirection;
        protected bool IsActive;
        
        private IBoundsCheckService _boundsService;

        public virtual void Initialize(Rigidbody rigidbody, float speed)
        {
            Rigidbody = rigidbody;
            Speed = speed;
            IsActive = true;
            TargetDirection = Vector3.zero;
        }

        public void SetBoundsService(IBoundsCheckService boundsService)
        {
            _boundsService = boundsService;
        }

        public abstract void FixedExecute(float fixedDeltaTime);

        public virtual void Stop()
        {
            IsActive = false;
            if (Rigidbody != null)
            {
                Rigidbody.velocity = Vector3.zero;
                Rigidbody.angularVelocity = Vector3.zero;
            }
        }

        protected Vector3 GetRandomDirection()
        {
            var angle = Random.Range(0f, 360f);
            return new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), 0f, Mathf.Sin(angle * Mathf.Deg2Rad)).normalized;
        }

        protected void ApplyRotation(Vector3 direction, float rotationSpeed = 10f)
        {
            if (direction == Vector3.zero || !Rigidbody)
            {
                return;
            }

            var targetRotation = Quaternion.LookRotation(direction);
            var newRotation = Quaternion.Slerp(Rigidbody.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
            Rigidbody.MoveRotation(newRotation);
        }

        protected void CheckAndCorrectBounds()
        {
            if (_boundsService == null || !Rigidbody)
            {
                return;
            }

            var currentPos = Rigidbody.position;
            if (_boundsService.IsOutOfBounds(currentPos))
            {
                var directionToCenter = _boundsService.GetDirectionToCenter(currentPos);
                TargetDirection = directionToCenter;
                
                var currentVelocity = Rigidbody.velocity;
                if (Vector3.Dot(currentVelocity.normalized, directionToCenter) < 0)
                {
                    Rigidbody.velocity = directionToCenter * currentVelocity.magnitude;
                }
            }
        }
    }
}
