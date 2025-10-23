using System;
using Assets.Scripts.StateMachine.Core;

namespace Assets.Scripts.StateMachine.Transitions
{
    public class FunctionalTransition : ITransition
    {
        private Func<bool> _condition;
        private IState _targetState;

        public FunctionalTransition(Func<bool> condition, IState targetState)
        {
            _condition = condition;
            _targetState = targetState;
        }

        public IState GetTargetState()
        {
            return _targetState;
        }

        public bool IsTriggered()
        {
            return _condition();
        }
    }
}
