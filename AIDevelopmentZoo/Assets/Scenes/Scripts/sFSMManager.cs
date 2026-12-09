using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;


//https://medium.com/@kamlesh90/difference-between-delegates-action-and-func-in-c-fbaca1ad1983 
//https://code.tutsplus.com/finite-state-machines-theory-and-implementation--gamedev-11867t 

//Uses Action Delegation type opposed to :Function that is present within the second tutorial.
//Delegate allows for a method to be stored within a variable and pass it as an argument. Similar to AS3's Function.
//Defines the signature that the method uses.

public class sFSMManager : MonoBehaviour
{

    //Can Alternatively be written as:
    //private Stack<Action> stack = new Stack<Action>();
    //This allows the use of stack.Pop, stack.Push, and stack.Peek. However I prefer to write my own stack functions. 
    private List<Action> stack = new List<Action>();

    public void Update()
    {
        Action currentState = GetCurrentState(); //Gets the current state and stores it in a delegate. 
        currentState?.Invoke(); //Checks if the currentState is not Null, if it isn't, it runs the line.
    }

    public Action PopState()
    {

        //AS3 has a built in Stack.Pop() function, C# doesn't. Unless I turn List<Action> into a Stack<Action> but that removes my control over those functions.
        //Takes the function that sits on the top of the stack and then removes it at its own position, returning that signature.
        //Doesn't progress if the stack count is empty. 

        if (stack.Count == 0)
        {
            return null;
        }

        Action top = stack[stack.Count - 1];
        stack.RemoveAt(stack.Count - 1);
        return top;
    }

    public void PushState(Action state)
    {
        //If the current state does not equal the new state, then that new state is added to the stack. 

        if (GetCurrentState() != state)
        {
            stack.Add(state);
        }
    }

    public Action GetCurrentState()
    {
        return stack.Count > 0 ? stack[stack.Count - 1] : null;
    }

}
