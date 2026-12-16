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

    public void PlayActionAnimation(string AnimationName)
    {
       
    }
    public IEnumerator PlayActionAnimation(string animationName, Entity parent)
    {
        Debug.Log("Animation played: " + animationName);
        parent.animator.SetTrigger(animationName);

        yield return null;

        AnimatorStateInfo state = parent.animator.GetCurrentAnimatorStateInfo(0);

        yield return new WaitUntil(() =>
            parent.animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f &&
            !parent.animator.IsInTransition(0)
        );
    }

}
