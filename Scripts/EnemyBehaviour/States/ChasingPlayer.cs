using Assets.Scripts.StateMachine;
using UnityEngine;

namespace Assets.Scripts.EnemyBehaviour
{
    public class ChasingPlayer : AbstractState
    {
        public ChasingPlayer(Transform target) : base()
        {
        }

        public override void OnStateActivation()
        {
        }

        public override void OnStateDeactivation()
        {
        }

        public override void UpdateState()
        {
            //Move towards the player
        }
    }
}
