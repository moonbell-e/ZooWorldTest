using System;
using System.Collections.Generic;
using Animals.Behaviours.Movement;
using Animals.Components;

namespace Animals.Behaviours.States
{
    public class AnimalStateMachine : IStateMachine
    {
        private readonly Dictionary<Type, IState> _states;
        private IState _currentState;

        public AnimalStateMachine(IMovementStrategy movementStrategy, StateConfig stateConfig,
            AnimalPhysicsComponent physicsComponent, AnimalVisualComponent visualComponent)
        {
            _states = new Dictionary<Type, IState>
            {
                { typeof(IdleState), new IdleState(this, stateConfig) },
                { typeof(MovingState), new MovingState(movementStrategy) },
                { typeof(EatingState), new EatingState(this, stateConfig) },
                { typeof(DeadState), new DeadState(movementStrategy, physicsComponent, visualComponent) }
            };

            _currentState = _states[typeof(IdleState)];
            _currentState.Enter();
        }

        public void SwitchState<T>() where T : class, IState
        {
            var type = typeof(T);
            
            if (_states.TryGetValue(type, out var state))
            {
                _currentState?.Exit();
                _currentState = state;
                _currentState.Enter();
            }
        }

        public void FixedUpdate()
        {
            _currentState?.FixedUpdate();
        }
    }
}
