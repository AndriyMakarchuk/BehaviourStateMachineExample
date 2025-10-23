using Assets.Scripts.StateMachine;
using UnityEngine;

namespace Assets.Scripts.EnemyBehaviour
{
    internal class Atack : AbstractState
    {
        private IState _continueWith;
        public Atack(IState continueWith, AtackData atackData) : base()
        {
            _continueWith = continueWith;
        }

        public override void OnStateActivation()
        {
            //Dealing damage to player
        }

        public override void OnStateDeactivation()
        {
        }

        public override void UpdateState()
        {
        }

        public override IState GetTransitionsState()
        {
            return base.GetTransitionsState() ?? _continueWith;
        }
    }
}
