using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class sNode
{
    [SerializeField] private bool walkable;
    [SerializeField] private Vector3 worldPos;

    public sNode(bool _walkable, Vector3 _worldPos)
    {
        walkable = _walkable;
        worldPos = _worldPos;
    }
}
