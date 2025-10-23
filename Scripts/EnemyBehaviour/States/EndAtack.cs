using Assets.Scripts.StateMachine.States;

namespace Assets.Scripts.EnemyBehaviour
{
    internal class EndAtack : DelayState
    {
        public EndAtack(IState stateAfterDelay, float delay) : base(stateAfterDelay, delay)
        {
        }
    }
}
