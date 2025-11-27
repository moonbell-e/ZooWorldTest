namespace Animals.Behaviours.States
{
    public class EatingState : IState
    {
        private readonly IStateMachine _stateMachine;
        private readonly StateConfig _config;
        private float _eatingTimer;

        public EatingState(IStateMachine stateMachine, StateConfig config)
        {
            _stateMachine = stateMachine;
            _config = config;
        }

        public void Enter()
        {
            _eatingTimer = _config.EatingDuration;
        }

        public void Exit()
        {
        }

        public void FixedUpdate()
        {
            _eatingTimer -= UnityEngine.Time.deltaTime;
            
            if (_eatingTimer <= 0f)
            {
                _stateMachine.SwitchState<MovingState>();
            }
        }
    }
}
