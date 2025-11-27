using Animals.Behaviours.Movement;
using Animals.Components;

namespace Animals.Behaviours.States
{
    public class StateMachineFactory : IStateMachineFactory
    {
        public IStateMachine Create(IMovementStrategy movementStrategy, StateConfig stateConfig, AnimalPhysicsComponent physics, AnimalVisualComponent visual)
        {
            return new AnimalStateMachine(movementStrategy, stateConfig, physics, visual);
        }
    }
}
