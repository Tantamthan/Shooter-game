using UnityEngine;

using System.Collections.Generic;

// Các trạng thái của Node
public enum NodeState { RUNNING, SUCCESS, FAILURE }

public abstract class Node
{
    public abstract NodeState Evaluate();
}


// Selector: Chạy các node con, nếu 1 cái thành công thì DỪNG lại và báo Success (Logic OR)
public class Selector : Node
{
    protected List<Node> nodes = new List<Node>();
    public Selector(List<Node> nodes) { this.nodes = nodes; }

    public override NodeState Evaluate()
    {
        foreach (var node in nodes)
        {
            switch (node.Evaluate())
            {
                case NodeState.RUNNING: return NodeState.RUNNING;
                case NodeState.SUCCESS: return NodeState.SUCCESS;
                case NodeState.FAILURE: continue;
            }
        }
        return NodeState.FAILURE;
    }
}

// Sequence: Chạy lần lượt các node con, tất cả phải thành công mới báo Success (Logic AND)
public class Sequence : Node
{
    protected List<Node> nodes = new List<Node>();
    public Sequence(List<Node> nodes) { this.nodes = nodes; }

    public override NodeState Evaluate()
    {
        bool anyChildRunning = false;
        foreach (var node in nodes)
        {
            switch (node.Evaluate())
            {
                case NodeState.RUNNING: anyChildRunning = true; continue;
                case NodeState.SUCCESS: continue;
                case NodeState.FAILURE: return NodeState.FAILURE;
            }
        }
        return anyChildRunning ? NodeState.RUNNING : NodeState.SUCCESS;
    }
}

// --- LEAF NODES (Nút lá - Thực thi) ---

// ActionNode: Thực hiện hành động cụ thể
public class ActionNode : Node
{
    public delegate NodeState NodeAction();
    private NodeAction action;
    public ActionNode(NodeAction action) { this.action = action; }
    public override NodeState Evaluate() => action();
}

// ConditionNode: Kiểm tra điều kiện (Trả về Success nếu đúng, Failure nếu sai)
public class ConditionNode : Node
{
    public delegate bool NodeCondition();
    private NodeCondition condition;
    public ConditionNode(NodeCondition condition) { this.condition = condition; }
    public override NodeState Evaluate() => condition() ? NodeState.SUCCESS : NodeState.FAILURE;
}