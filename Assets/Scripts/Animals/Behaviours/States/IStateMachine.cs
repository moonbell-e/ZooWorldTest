namespace Animals.Behaviours.States
{
    public interface IStateMachine
    {
        void SwitchState<T>() where T : class, IState;
        void FixedUpdate();
    }
}
