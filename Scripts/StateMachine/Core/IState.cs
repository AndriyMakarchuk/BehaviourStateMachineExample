using System;
using Assets.Scripts.StateMachine.Core;

public interface IState
{
    public void UpdateState();
    public void AddTransition(ITransition transition);
    public void OnStateActivation();
    public void OnStateDeactivation();
    public IState GetTransitionsState();
}
