// In decorator nodes, a single child node is modified based on a condition.
// The decorator node returns FAILURE if the condition is not met
// It returns the result of the child node if the condition is met

using System.Collections.Generic;
using UnityEngine;

public class DecoratorNode : BTNode
{
    public BTNode child;
    public System.Func<bool> condition;  // Function that returns a boolean condition

    public DecoratorNode(System.Func<bool> conditionFunction)
    {
        condition = conditionFunction;
    }
    // The decorator node checks the condition before executing its child node.
    public override NodeStatus Execute()
    {
        if (condition == null || !condition())
        {
            return NodeStatus.FAILURE;
        }
        if (child != null)
        {
            return child.Execute();
        }
        return NodeStatus.FAILURE;
    }
}
