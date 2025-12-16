// In sequence nodes, each child node is executed in order until one fails.
// The sequence node returns FAILURE if any child returns FAILURE
// It returns RUNNING if any child returns RUNNING
// It returns SUCCESS only if all children return SUCCESS

using System.Collections.Generic;
using UnityEngine;

public class SequenceNode : BTNode
{
    public List<BTNode> children = new List<BTNode>();

    public override NodeStatus Execute()
    {
        foreach (BTNode child in children)
        {
            NodeStatus childStatus = child.Execute();
            if (childStatus == NodeStatus.FAILURE)
            {
                return NodeStatus.FAILURE;
            }
            if (childStatus == NodeStatus.RUNNING)
            {
                return NodeStatus.RUNNING;
            }
        }
        return NodeStatus.SUCCESS;
    }
}
