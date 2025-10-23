using UnityEngine;

namespace Assets.Scripts.StateMachine.States
{
    public class DelayState : AbstractState
    {
        private float _activationTime;
        private float _delay;
        private IState _stateAfterDelay;

        public DelayState(IState stateAfterDelay, float delay) : base()
        {
            _delay = delay;
            _stateAfterDelay = stateAfterDelay;
        } 

        public override void OnStateActivation()
        {
            _activationTime = Time.time;
        }

        public override void OnStateDeactivation()
        {
        }

        public override void UpdateState()
        {
        }

        public override IState GetTransitionsState()
        {
            return base.GetTransitionsState() 
                ?? (Time.time - _activationTime >= _delay
                    ? _stateAfterDelay
                    : null);
        }
    }
}
