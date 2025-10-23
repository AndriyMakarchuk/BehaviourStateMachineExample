using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.StateMachine
{
    public abstract class AbstractMonoBehaviourStateMachine : MonoBehaviour
    {
        private IList<IState> _states = new List<IState>();
        private IState _currentState;

        public AnyState AnyState { get; } = new AnyState();

        private void Update()
        {
            CheckTransitions();
            _currentState?.UpdateState();
        }

        protected void AddState(IState state)
        {
            _states.Add(state);
            if(_states.Count == 1)
            {
                _currentState = state;
            }
        }

        private void CheckTransitions()
        {
            if (_currentState == null)
                return;

            IState targetState = AnyState.GetTransitionsState() ?? _currentState.GetTransitionsState();

            if(targetState != null)
            {
                _currentState.OnStateDeactivation();
                if (!_states.Contains(targetState))
                {
                    throw new System.Exception("Target state is not part of the state machine");
                }
                _currentState = targetState;
                _currentState.OnStateActivation();

                CheckTransitions();
            }
        }
    }
}
