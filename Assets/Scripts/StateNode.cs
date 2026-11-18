using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public interface TransitionCondition
{
    bool shouldTransition();
}

public class StateNode
{
    public String name;
    private List<StateNode> stateTransitions;
    private List<TransitionCondition> transitionConditions;

    public void addConnectedState(StateNode state, TransitionCondition transitionCondition)
    {
        stateTransitions.Add(state);
        transitionConditions.Add(transitionCondition);
    }

    public StateNode getTransitionOrNull()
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
