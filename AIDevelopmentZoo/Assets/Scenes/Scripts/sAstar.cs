using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using System.Diagnostics;

public class sAstar : MonoBehaviour
{
    sPathReqM PathReq;
    sGrid grid;

    private void Awake()
    {
        PathReq = GetComponent<sPathReqM>();
        grid = GetComponent<sGrid>();
    }

    private void Update()
    {
        
    }

    public void StartFindPath(Vector3 startPos,Vector3 targetPos)
    {
        StartCoroutine(FindPath(startPos, targetPos));
    }

    IEnumerator FindPath(Vector3 startPos, Vector3 targPos)
    {
        Stopwatch sw= new Stopwatch();
        sw.Start();

        Vector3[] waypoints = new Vector3[0];
        bool pathSuccess = false;

        sNode startNode = grid.NodeFromWorldPoint(startPos);
        sNode targetNode = grid.NodeFromWorldPoint(targPos);

        if(startNode.walkable && targetNode.walkable)
        {
            sHeap<sNode> openset = new sHeap<sNode>(grid.MaxSize);
            HashSet<sNode> closedSet = new HashSet<sNode>();
            openset.Add(startNode);

            while (openset.Count > 0)
            {
                sNode currentNode = openset.RemoveFirst();
                closedSet.Add(currentNode);

                if (currentNode == targetNode)
                {
                    sw.Stop();
                    print("Path Found: " + sw.ElapsedMilliseconds + "ms");
                    pathSuccess = true;

                    break;
                }

                foreach (sNode neighbour in grid.GetNeighbours(currentNode))
                {
                    if (!neighbour.walkable || closedSet.Contains(neighbour))
                    {
                        continue;
                    }
                    int newMovementCostToNeighbour = currentNode.gCost + GetDistance(currentNode, neighbour);
                    if (newMovementCostToNeighbour < neighbour.gCost || !openset.Contains(neighbour))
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
        yield return null;
        if (pathSuccess)
        {
            waypoints = RetracePath(startNode, targetNode);
        }
        PathReq.FinishedProcessingPath(waypoints, pathSuccess);
    }

    Vector3[] RetracePath(sNode startNode,sNode endNode)
    {
        List<sNode> path = new List<sNode>();
        sNode currentNode = endNode;

        while(currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }
        Vector3[] waypoints = SimplifyPath(path);
        Array.Reverse(waypoints);
        return waypoints;
    }

    Vector3[] SimplifyPath(List<sNode> path)
    {
        List<Vector3> waypoints = new List<Vector3>();
        Vector2 directionOld = Vector2.zero;

        for (int i = 1; i < path.Count; i++)
        {
            Vector2 directionNew = new Vector2(path[i - 1].gridX - path[i].gridX, path[i - 1].gridY - path[i].gridY);
            if (directionNew != directionOld)
            {
                waypoints.Add(path[i].worldPos);
            }
            directionOld = directionNew;
        }

        return waypoints.ToArray();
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
