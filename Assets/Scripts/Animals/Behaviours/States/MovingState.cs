using Animals.Behaviours.Movement;
using UnityEngine;

namespace Animals.Behaviours.States
{
    public class MovingState : IState
    {
        private readonly IMovementStrategy _movementStrategy;

        public MovingState(IMovementStrategy movementStrategy)
        {
            _movementStrategy = movementStrategy;
        }

        public void Enter()
        {
        }

        public void Exit()
        {
            _movementStrategy.Stop();
        }

        public void FixedUpdate()
        {
            _movementStrategy.FixedExecute(Time.fixedDeltaTime);
        }
    }
}
