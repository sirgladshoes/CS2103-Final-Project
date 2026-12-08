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

        /// <summary>
        /// adds a connected state and supplies a transition condition
        /// </summary>
        /// <param name="state">the name of the connected state</param>
        /// <param name="transitionCondition">the condition on which to transition to this state</param>
        public void addConnectedState(String state, Func<bool> transitionCondition)
        {
            stateTransitions.Add(state);
            transitionConditions.Add(transitionCondition);
        }

        /// <summary>
        /// gets the name of the state with a true transition condition or null if none
        /// </summary>
        /// <returns>the name of the state to transition to</returns>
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

    /// <summary>
    /// assigns the current state and calls the transition function
    /// </summary>
    /// <param name="name">the name of the state to switch to</param>
    public void setState(String name)
    {
        currentStateName = name;
        currentState = states[name];
        stateTransitionFunction.Invoke(name);
    }

    /// <summary>
    /// adds a state to the statemachine
    /// </summary>
    /// <param name="name">the name of the state to add</param>
    public void addState(String name)
    {
        StateNode newState = new StateNode();
        states.Add(name, newState);
    }

    /// <summary>
    /// assigns the function to be called when the statemachine transitions states
    /// </summary>
    /// <param name="transitionFunction">the function to call</param>
    public void setTransitionFunction(Action<String> transitionFunction)
    {
        stateTransitionFunction = transitionFunction;
    }

    /// <summary>
    /// adds a transition condition between two states
    /// </summary>
    /// <param name="from">the state to transition from</param>
    /// <param name="to">the state to transition to</param>
    /// <param name="condition">the condition for state transition</param>
    public void addTransition(String from, String to, Func<bool> condition)
    {
        states[from].addConnectedState(to, condition);
    }

    /// <summary>
    /// updates the statemachine
    /// checks for state transitions and assigns current state if needed
    /// </summary>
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

    /// <summary>
    /// gets the name of the current state
    /// </summary>
    /// <returns>the name of the current state</returns>
    public String getCurrentState()
    {
        return currentStateName;
    }
}
