using Assets.Scripts.StateMachine;

namespace Assets.Scripts.EnemyBehaviour
{
    internal class Dead : AbstractState
    {
        public override void OnStateActivation()
        {
            //Play death animation
        }

        public override void OnStateDeactivation()
        {
        }

        public override void UpdateState()
        {
        }
    }
}
