namespace Animals.Behaviours.States
{
    public interface IState
    {
        void Enter();
        void Exit();
        void FixedUpdate();
    }
}
