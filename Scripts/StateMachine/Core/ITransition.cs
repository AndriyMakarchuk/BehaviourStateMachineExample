namespace Assets.Scripts.StateMachine.Core
{
    public interface ITransition
    {
        public bool IsTriggered();
        public IState GetTargetState();
    }
}
