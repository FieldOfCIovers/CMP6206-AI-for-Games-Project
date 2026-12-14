using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class sNode
{
    [SerializeField] public bool walkable;
    [SerializeField] public Vector3 worldPos;
    [SerializeField] public int gridX;
    [SerializeField] public int gridY;
    [SerializeField] public int gCost;
    [SerializeField] public int hCost;
    [SerializeField] public sNode parent;


    public sNode(bool _walkable, Vector3 _worldPos, int _gridX, int _gridY)
    {
        walkable = _walkable;
        worldPos = _worldPos;
        gridX = _gridX;
        gridY = _gridY;
    }

    public int fCost
    {
        get { return gCost + hCost; }
    }
}
