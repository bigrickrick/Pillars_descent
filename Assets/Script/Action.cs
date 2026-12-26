using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class Action : ScriptableObject
{
    public MakeButton Icon;
    public string Name;
    public abstract IEnumerator Active(Entity parent);

    public enum Type
    {
        Melee,
        Range
    }
    public Type ActionType;
    public List<TimedInput> Inputs;

   

}
