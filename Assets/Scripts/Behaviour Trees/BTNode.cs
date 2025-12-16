//This is a base class for behavior tree nodes in a game AI system.

public class BTNode
{
   public virtual NodeStatus Execute()  
   {
       return NodeStatus.FAILURE;  
    }
}
