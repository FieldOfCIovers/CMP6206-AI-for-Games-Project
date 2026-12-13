using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class sNode
{
    [SerializeField] public bool walkable;
    [SerializeField] public Vector3 worldPos;

    public sNode(bool _walkable, Vector3 _worldPos)
    {
        walkable = _walkable;
        worldPos = _worldPos;
    }
}
