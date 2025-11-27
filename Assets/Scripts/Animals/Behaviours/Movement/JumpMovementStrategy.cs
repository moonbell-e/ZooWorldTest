using UnityEngine;

namespace Animals.Behaviours.Movement
{
    public class JumpMovementStrategy : BaseMovementStrategy
    {
        private readonly float _jumpInterval;
        private readonly float _jumpForce;
        private readonly float _jumpHeight;
        private readonly float _jumpHeightMultiplier;
        private readonly float _groundVelocityThreshold;
        private readonly float _groundHeightThreshold;
        
        private float _jumpTimer;
        private bool _isGrounded;
        
        public JumpMovementStrategy(float jumpInterval, 
            float jumpDistance, 
            float jumpHeight, 
            float jumpHeightMultiplier,
            float jumpForceMultiplier,
            float groundVelocityThreshold,
            float groundHeightThreshold)
        {
            _jumpInterval = jumpInterval;
            _jumpForce = jumpDistance * jumpForceMultiplier;
            _jumpHeight = jumpHeight;
            _jumpHeightMultiplier = jumpHeightMultiplier;
            _groundVelocityThreshold = groundVelocityThreshold;
            _groundHeightThreshold = groundHeightThreshold;
        }

        public override void Initialize(Rigidbody rigidbody, float speed)
        {
            base.Initialize(rigidbody, speed);
            _jumpTimer = _jumpInterval;
            _isGrounded = true;
            TargetDirection = GetRandomDirection();
        }

        public override void FixedExecute(float fixedDeltaTime)
        {
            if (!IsActive || !Rigidbody)
            {
                return;
            }

            CheckAndCorrectBounds();

            _isGrounded = Mathf.Abs(Rigidbody.velocity.y) < _groundVelocityThreshold && Rigidbody.position.y < _groundHeightThreshold;

            if (_isGrounded)
            {
                _jumpTimer -= fixedDeltaTime;
                
                if (_jumpTimer <= 0f)
                {
                    PerformJump();
                    _jumpTimer = _jumpInterval;
                }
            }

            if (TargetDirection != Vector3.zero)
            {
                ApplyRotation(TargetDirection);
            }
        }

        private void PerformJump()
        {
            TargetDirection = GetRandomDirection();
            
            var jumpVector = TargetDirection * _jumpForce + Vector3.up * (_jumpHeight * _jumpHeightMultiplier);
            Rigidbody.AddForce(jumpVector, ForceMode.Impulse);
        }
    }
}
