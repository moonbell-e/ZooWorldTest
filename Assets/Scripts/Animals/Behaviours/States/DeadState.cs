using Animals.Behaviours.Movement;
using Animals.Components;

namespace Animals.Behaviours.States
{
    public class DeadState : IState
    {
        private readonly IMovementStrategy _movement;
        private readonly AnimalPhysicsComponent _physics;
        private readonly AnimalVisualComponent _visual;

        public DeadState(IMovementStrategy movement, AnimalPhysicsComponent physics, AnimalVisualComponent visual)
        {
            _movement = movement;
            _physics = physics;
            _visual = visual;
        }

        public void Enter()
        {
            _movement.Stop();
            _physics.Disable();
            _visual.Disable();
        }
        public void Exit()
        {
        }

        public void FixedUpdate()
        {
        }
    }
}
