using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;

public class sAstar : MonoBehaviour
{
    public Transform seeker, target;


    sGrid grid;

    private void Awake()
    {
        grid = GetComponent<sGrid>();
    }

    private void Update()
    {
        FindPath(seeker.position, target.position);
    }

    void FindPath(Vector3 startPos, Vector3 targPos)
    {
        sNode startNode = grid.NodeFromWorldPoint(startPos);
        sNode targetNode = grid.NodeFromWorldPoint(targPos);

        List<sNode> openset = new List<sNode>();
        HashSet<sNode> closedSet = new HashSet<sNode>();
        openset.Add(startNode);

        while (openset.Count > 0)
        {
            sNode currentNode = openset[0];
            for (int i = 1; i < openset.Count; i++)
            {
                if (openset[i].fCost < currentNode.fCost || openset[i].fCost == currentNode.fCost && openset[i].hCost < currentNode.hCost)
                {
                    currentNode = openset[i];
                }
            }
            openset.Remove(currentNode);
            closedSet.Add(currentNode);

            if (currentNode == targetNode)
            {
                RetracePath(startNode,targetNode);
                return;
            }

            foreach (sNode neighbour in grid.GetNeighbours(currentNode))
            {
                if (!neighbour.walkable || closedSet.Contains(neighbour))
                {
                    continue;
                }
                int newMovementCostToNeighbour = currentNode.gCost + GetDistance(currentNode, neighbour);
                if (newMovementCostToNeighbour<neighbour.gCost|| !openset.Contains(neighbour))
                {
                    neighbour.gCost = newMovementCostToNeighbour;
                    neighbour.hCost = GetDistance(neighbour, targetNode);
                    neighbour.parent = currentNode;

                    if (!openset.Contains(neighbour))
                    {
                        openset.Add(neighbour);
                    }
                }

            }
        }
    }

    void RetracePath(sNode startNode,sNode endNode)
    {
        List<sNode> path = new List<sNode>();
        sNode currentNode = endNode;

        while(currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }
        path.Reverse();

        grid.path = path;
    }

    int GetDistance(sNode nodeA, sNode nodeB)
    {
        int distanceX = Mathf.Abs(nodeA.gridX - nodeB.gridX);
        int distanceY = Mathf.Abs(nodeA.gridY - nodeB.gridY);

        if (distanceX > distanceY)
        {
            return 14*distanceY+10*(distanceX-distanceY);
        }
        else
        {
            return 14*distanceX+10*(distanceY-distanceX);
        }
    }
}
