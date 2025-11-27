namespace Animals.Behaviours.States
{
    public class IdleState : IState
    {
        private readonly IStateMachine _stateMachine;
        private readonly StateConfig _config;
        private float _idleTimer;

        public IdleState(IStateMachine stateMachine, StateConfig config)
        {
            _stateMachine = stateMachine;
            _config = config;
        }

        public void Enter()
        {
            _idleTimer = _config.IdleDuration;
        }

        public void Exit()
        {
        }

        public void FixedUpdate()
        {
            _idleTimer -= UnityEngine.Time.deltaTime;
            
            if (_idleTimer <= 0f)
            {
                _stateMachine.SwitchState<MovingState>();
            }
        }
    }
}
