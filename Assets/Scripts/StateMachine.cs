using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;

public interface TransitionCondition
{
    bool shouldTransition();
}

public class StateMachine
{
    private Dictionary<String, StateNode> states;
    private StateNode currentState = null;
    private String currentStateName;
    public void setState(String name)
    {
        currentStateName = name;
        currentState = states[name];
    }

    public void addState(String name)
    {
        StateNode newState = new StateNode();
        states.Add(name, newState);
    }

    public void addTransition(String from, String to, TransitionCondition condition)
    {
        states[from].addConnectedState(to, condition);
    }

    public void tick()
    {
        String transition = currentState.getTransitionOrNull();
        if (transition != null)
        {
           setState(transition);
        }
    }

    public String getCurrentState()
    {
        return currentStateName;
    }
}

class StateNode
{
    private List<String> stateTransitions;
    private List<TransitionCondition> transitionConditions;

    public void addConnectedState(String state, TransitionCondition transitionCondition)
    {
        stateTransitions.Add(state);
        transitionConditions.Add(transitionCondition);
    }

    public String getTransitionOrNull()
    {
        for(int i = 0; i < stateTransitions.Count; i++)
        {
            if (transitionConditions[i].shouldTransition())
            {
                return stateTransitions[i];
            }
        }
        return null;
    }

}
