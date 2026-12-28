using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Random = UnityEngine.Random;
using UnityEngine.InputSystem;
using UnityEngine.Apple;

public class sChickenAIManager : MonoBehaviour
{

    private float x;

    //Seeds Variables
    [SerializeField] private float spawnHeight = 10f;
    [SerializeField] private GameObject seedPrefab;
    private List<GameObject> seedLocations = new List<GameObject>();
    private GameObject targetSeed;
    private Vector3 seedsPos;

    //Chicken Variables
    [SerializeField] private GameObject characterObject;
    [SerializeField] private float wanderRadius = 10f;
    [SerializeField] private float idleTime = 5f;
    [SerializeField] private float eatDistance = 1f;

    private Vector3 charPos;
    private Vector3 charVel;
    private int randomChoice;
    private List<int> weightedRandomList = new List<int>();
    private float idleTimer;
    private bool isMoving;

    //AStar Variables
    [SerializeField] private float finalApproachRange = 3f;
    [SerializeField] private float reachDistance = 0.5f;
    [SerializeField] float speed = 5;
    Vector3[] path;
    int targetIndex;
    private float turnSpeed = 360f;
    //public Transform target;

    //Script References
    sPathReqM PathRequest;
    sFSMManager brain;

    void Start()
    {
        charPos = characterObject.transform.position;
        brain = new sFSMManager();
        brain.PushState(MakeDecision);
    }

    void PlantSeeds()
    {

        var pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame)
        {
            return;
        }

        var ray = Camera.main.ScreenPointToRay(pointer.position.ReadValue());
        if (Physics.Raycast(ray, out var hit))
        {
            Vector3 spawnPos = hit.point + Vector3.up * spawnHeight;
            GameObject seed = Instantiate(seedPrefab, spawnPos, Quaternion.identity);
            seedLocations.Add(seed);

            Debug.Log($"Spawned {seed.name} at {spawnPos}, seed count: {seedLocations.Count}", seed);
        }

        //var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        //RaycastHit hit = new RaycastHit();

        //if (Physics.Raycast(ray, out hit))
        //{
        //    Debug.Log(hit.collider.gameObject.name);
        //}
    }

    void MakeDecision()
    {
        //Temp code so it doesn't break the else statement
        if (x == 1.0f)
        {

        }

        //if player taps the glass{
        //Brain.PopState();
        //Brain.PushState(RunAway);
        //}

        else
        {
            brain.PopState();
            brain.PushState(Idle);
        }

    }

    Vector3 GetRandomPoint()
    {
        Vector2 circle = Random.insideUnitCircle * wanderRadius;
        return charPos + new Vector3(circle.x, 0f, circle.y);
    }



    void Idle()
    {
        //Debug.Log("entering idle");
        idleTimer += Time.deltaTime;
        if (idleTimer < idleTime)
        {
            return;
        }
        idleTimer = 0f;

        randomListPicker();
        randomChoice = Random.Range(0, weightedRandomList.Count);

        brain.PopState();
        switch (weightedRandomList[randomChoice])
        {
            case 0:

                brain.PushState(MoveToRandom);
                break;
            case 1:
                brain.PushState(FindSeeds);
                break;
            case 2:
                brain.PushState(PeckGround);
                break;
        }
    }

    void randomListPicker()
    {
        for (int i = 0; i < 12; i++)
        {
            randomChoice = Random.Range(0, 3);
            weightedRandomList.Add(randomChoice);
        }

    }

    void MoveToRandom()
    {
        //Debug.Log("moving randomly");
        if (isMoving)
        {
            return;
        }
        isMoving = true;
        sPathReqM.RequestPath(transform.position, GetRandomPoint(), OnPathFound);
    }

    void FindSeeds()
    {
        //Debug.Log("finding the seed");
        if (isMoving)
        {
            return;
        }

        if (seedLocations.Count == 0)
        {
            brain.PopState();
            brain.PushState(MoveToRandom);
            return;
        }

        targetSeed = seedLocations[0];

        foreach (GameObject seed in seedLocations)
        {
            if (Vector3.Distance(transform.position, seed.transform.position) < Vector3.Distance(transform.position, targetSeed.transform.position))
            {
                targetSeed = seed;
            }
        }

        Vector3 destination = targetSeed.transform.position;
        destination.y = transform.position.y;

        isMoving = true;
        sPathReqM.RequestPath(transform.position, destination, OnPathFound);



    }

    void PeckGround()
    {
        brain.PopState();
        brain.PushState(Idle);
    }

    public void OnPathFound(Vector3[] newPath, bool pathSuccessful)
    {
        if (pathSuccessful && newPath.Length > 0)
        {
            path = newPath;
            targetIndex = 0;
            StopCoroutine("FollowPath");
            StartCoroutine("FollowPath");
        }
        else
        {
            isMoving = false;
            targetSeed = null;
            brain.PopState();
            brain.PushState(Idle);
        }
    }


    IEnumerator FollowPath()
    {

        while (targetIndex < path.Length)
        {
            Vector3 toWaypoint = path[targetIndex] - transform.position;
            toWaypoint.y = 0f;

            if (toWaypoint.magnitude <= reachDistance)
            {
                targetIndex++;
                continue;
            }

            Quaternion targetRotation = Quaternion.LookRotation(toWaypoint);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, targetRotation, turnSpeed * Time.deltaTime);

            float alignment = Mathf.Clamp01(Vector3.Dot(transform.forward, toWaypoint.normalized));
            transform.position += transform.forward * speed * alignment * alignment * Time.deltaTime;
            yield return null;
        } 

        float timer = 0f;
        while (targetSeed != null && timer < 3f)
        {
            Vector3 toSeed = targetSeed.transform.position - transform.position;
            toSeed.y = 0f;

            if (toSeed.magnitude <= eatDistance || toSeed.magnitude > finalApproachRange)
            {
                break;
            }

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, Quaternion.LookRotation(toSeed), turnSpeed * Time.deltaTime);
            transform.position = Vector3.MoveTowards(
                transform.position, transform.position + toSeed, speed * Time.deltaTime);

            timer += Time.deltaTime;
            yield return null;
        }

        EatSeed();

        isMoving = false;
        brain.PopState();
        brain.PushState(Idle);
    }

    void EatSeed()
    {
        if (targetSeed == null) return;

        Vector3 toSeed = targetSeed.transform.position - transform.position;
        toSeed.y = 0f;

        if (toSeed.magnitude <= eatDistance)
        {
            seedLocations.Remove(targetSeed);
            Destroy(targetSeed);
        }
        else
        {
            Debug.Log($"Path ended {toSeed.magnitude} units from the seed");
        }

        targetSeed = null;
    }

    public void OnDrawGizmos()
    {
        if (path != null)
        {
            for (int i = targetIndex; i < path.Length; i++)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawCube(path[i], Vector3.one);
                if (i == targetIndex)
                {
                    Gizmos.DrawLine(transform.position, path[i]);
                }
                else
                {
                    Gizmos.DrawLine(path[i - 1], path[i]);
                }
            }
        }
    }



    // Update is called once per frame
    void Update()
    {
        brain.Update();
        PlantSeeds();
    }

}
