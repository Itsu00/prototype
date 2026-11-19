using System;
using System.Collections.Generic;

public enum NodeResult
{
    SUCCESS,
    FAILURE,
    RUNNING
}

public abstract class Node
{
    public abstract NodeResult Tick();
}

public class ActionNode : Node
{
    private Func<NodeResult> action_;
    public ActionNode(Func<NodeResult> action) { action_ = action; }
    public override NodeResult Tick()
    {
        if (action_ != null) return action_();
        return NodeResult.FAILURE;
    }
}

public class ConditionNode : Node
{
    private Func<bool> condition_;
    public ConditionNode(Func<bool> condition) { condition_ = condition; }
    public override NodeResult Tick()
    {
        if (condition_ != null)
        {
            return condition_() ? NodeResult.SUCCESS : NodeResult.FAILURE;
        }
        return NodeResult.FAILURE;
    }
}

public class Sequence : Node
{
    private List<Node> children_ = new List<Node>();
    public void AddChildren(Node child) { children_.Add(child); }
    public override NodeResult Tick()
    {
        foreach (var child in children_)
        {
            NodeResult result = child.Tick();
            if (result == NodeResult.FAILURE) return result;
            if (result == NodeResult.RUNNING) return result;
        }
        return NodeResult.SUCCESS;
    }
}

public class Selector : Node
{
    private List<Node> children_ = new List<Node>();
    public void AddChildren(Node child) { children_.Add(child); }
    public override NodeResult Tick()
    {
        foreach (var child in children_)
        {
            NodeResult result = child.Tick();
            if (result == NodeResult.SUCCESS) return result;
            if (result == NodeResult.RUNNING) return result;
        }
        return NodeResult.FAILURE;
    }
}
