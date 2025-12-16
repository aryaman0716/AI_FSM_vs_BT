// In selector nodes, each child node is executed in order until one succeeds.
// The selector node returns SUCCESS if any child returns SUCCESS
// It returns RUNNING if any child returns RUNNING
// It returns FAILURE only if all children return FAILURE

using System.Collections.Generic;
using UnityEngine;

public class SelectorNode : BTNode
{
    public List<BTNode> children = new List<BTNode>();
    public override NodeStatus Execute()
    {
        foreach (BTNode child in children)
        {
            NodeStatus childStatus = child.Execute();
            if (childStatus == NodeStatus.SUCCESS)
            {
                return NodeStatus.SUCCESS;
            }
            if (childStatus == NodeStatus.RUNNING)
            {
                return NodeStatus.RUNNING;
            }
        }
        return NodeStatus.FAILURE;
    }
}
