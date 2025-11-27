using Animals.Behaviours.Movement;
using Animals.Components;

namespace Animals.Behaviours.States
{
    public interface IStateMachineFactory
    {
        IStateMachine Create(IMovementStrategy movementStrategy, StateConfig stateConfig, AnimalPhysicsComponent physics, AnimalVisualComponent visual);
    }
}
