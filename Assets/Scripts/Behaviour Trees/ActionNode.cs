// Action node in a behavior tree that executes a specific action and returns its status.
// The action is defined as a delegate function passed during the node's construction.
// The node returns the status provided by the action function when executed.

using System.Collections.Generic;
using UnityEngine;

public class ActionNode : BTNode
{
    public System.Func<NodeStatus> action;  
    public ActionNode(System.Func<NodeStatus> actionFunction)  
    {
        action = actionFunction;
    } 
    public override NodeStatus Execute()
    {
        if (action != null)
        {
            return action();
        }
        return NodeStatus.FAILURE;
    }
}
