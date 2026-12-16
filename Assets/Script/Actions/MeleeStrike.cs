using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu]
public class MeleeStrike : Action
{
    public int Damage;

    public override IEnumerator Active(Entity parent)
    {
        QuickTimeEvent.Instance.CopyInputList(Inputs);

        yield return QuickTimeEvent.Instance.CreateQuickTime();

        yield return PlayActionAnimation("MeleeAttack", parent);
        
        parent.GettargetEntity().RecieveDamage(QuickTimeEvent.Instance.GetSuccess());
        yield return parent.GettargetEntity().PlayAnimation("Damaged");

        Debug.Log(parent + " Performs strike to " +
                  parent.GettargetEntity() +
                  " For " + QuickTimeEvent.Instance.GetSuccess() + " damage!");
       
    }

}
