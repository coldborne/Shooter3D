using System;
using System.Collections.Generic;

public class StateMachine
{
    private readonly Dictionary<Type, IState> _states = new Dictionary<Type, IState>();

    private IState _currentState;

    public void AddState(IState state)
    {
        _states.Add(state.GetType(), state);
    }

    public void SetState<TState>() where TState : IState
    {
        IState nextState = _states[typeof(TState)];

        if (nextState == _currentState)
        {
            return;
        }

        _currentState?.Exit();
        _currentState = nextState;
        _currentState.Enter();
    }

    public void Update()
    {
        _currentState?.Update();
    }
}
