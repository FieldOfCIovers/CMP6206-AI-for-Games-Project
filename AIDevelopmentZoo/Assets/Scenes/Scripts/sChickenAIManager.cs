using UnityEngine;
using Random = UnityEngine.Random;
using System;
using System.Collections;
using System.Collections.Generic;

public class sChickenAIManager : MonoBehaviour
{
    [SerializeField] private GameObject characterObject;
    private Vector3 charPos;
    private Vector3 charVel;
    private Vector3 seedsPos;
    private float x ;
    private int randomChoice;
    private List<int> weightedRandomList = new List<int>();
    
    sFSMManager brain;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        charPos = characterObject.transform.position;
        brain = new sFSMManager();
        brain.PushState(MakeDecision);
    }

    void MakeDecision()
    {
        //Temp code so it doesn't break the else statement
        if(x == 1.0f) {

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

    void Idle()
    {
        randomListPicker();
        new WaitForSeconds (5f);
        randomChoice = Random.Range(0, weightedRandomList.Count);

        switch (weightedRandomList[randomChoice])
        {
            case 0:
                brain.PopState();
                brain.PushState(MoveToRandom);
                break;
            case 1:
                brain.PopState();
                brain.PushState(FindSeeds);
                break;
            case 2:
                brain.PopState();
                brain.PushState(PeckGround);
                break;
        }
    }

    void randomListPicker()
    {
        for (int i = 0; i<12 ;i++) {
            randomChoice = Random.Range(0, 3);
            weightedRandomList.Add(randomChoice);
        }

    }

    void MoveToRandom()
    {

    }

    void FindSeeds()
    {

    }

    void PeckGround()
    {

    }

    void RunAway()
    {

    }

    


    // Update is called once per frame
    void Update()
    {
        
    }

}
