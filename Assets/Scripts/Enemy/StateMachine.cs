using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class StateMachine
{
    private class StateNode
    {
        private List<String> stateTransitions = new List<string>();
        private List<Func<bool>> transitionConditions = new List<Func<bool>>();

        public void addConnectedState(String state, Func<bool> transitionCondition)
        {
            stateTransitions.Add(state);
            transitionConditions.Add(transitionCondition);
        }

        public String getTransitionOrNull()
        {
            for(int i = 0; i < stateTransitions.Count; i++)
            {
                if (transitionConditions[i].Invoke())
                {
                    return stateTransitions[i];
                }
            }
            return null;
        }

    }

    private Dictionary<String, StateNode> states = new Dictionary<string, StateNode>();
    private StateNode currentState = null;
    private String currentStateName;
    private Action<String> stateTransitionFunction = null;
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

    public void setTransitionFunction(Action<String> transitionFunction)
    {
        stateTransitionFunction = transitionFunction;
    }

    public void addTransition(String from, String to, Func<bool> condition)
    {
        states[from].addConnectedState(to, condition);
    }

    public void tick()
    {
        if (currentState == null)
        {
            return;
        }
        String transition = currentState.getTransitionOrNull();
        if (transition != null)
        {
            if (stateTransitionFunction != null){
                stateTransitionFunction.Invoke(transition);
            } 
           setState(transition);
        }
    }

    public String getCurrentState()
    {
        return currentStateName;
    }
}
