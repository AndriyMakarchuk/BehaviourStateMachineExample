using Assets.Scripts.StateMachine.States;

namespace Assets.Scripts.EnemyBehaviour
{
    public class Stunned : DelayState
    {
        public Stunned(IState stateAfterDelay, float delay) : base(stateAfterDelay, delay)
        {
        }
        public override void OnStateActivation()
        {
            // Play stunned animation
            base.OnStateActivation();
        }
    }
}
