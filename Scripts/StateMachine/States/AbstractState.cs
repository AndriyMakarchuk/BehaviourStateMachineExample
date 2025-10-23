using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.StateMachine.Core;

namespace Assets.Scripts.StateMachine
{
    public abstract class AbstractState : IState
    {
        private LinkedList<ITransition> _transitions;

        public AbstractState()
        {
            _transitions = new LinkedList<ITransition>();
        }

        public void AddTransition(ITransition transition)
        {
            _transitions.AddLast(transition);
        }

        public virtual IState GetTransitionsState()
        {
            return _transitions.Where(t => t.IsTriggered())
                                .FirstOrDefault()
                                    ?.GetTargetState();
        }

        public abstract void UpdateState();
        public abstract void OnStateActivation();
        public abstract void OnStateDeactivation();
    }
}
