using Assets.Scripts.StateMachine.States;

namespace Assets.Scripts.EnemyBehaviour
{
    public class PrepareAtack : DelayState
    {
        public PrepareAtack(IState stateAfterDelay, float delay) : base(stateAfterDelay, delay)
        {
        }

        public override void OnStateActivation()
        {
            // Play attack preparation animation
            base.OnStateActivation();
        }
    }
}
