using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class Entity : MonoBehaviour
{
    public int CurrentHealth;
    public EntityData entityData;
    private int MaxHealth;

    private string Name;
    private Sprite sprite;
    private bool Isplayer;
    public Animator animator;

    public List<Action> ActionList;
    protected virtual void Awake()
    {
        SetData();
    }
    

    public AbilityManager abilities;
    

    [SerializeField] private Entity target;

    private void SetData()
    {
        if (abilities != null)
        {
            abilities.Initialize(this);
        }
        animator = GetComponent<Animator>();

        if (animator != null && entityData != null && entityData.controller != null)
        {
            animator.runtimeAnimatorController = entityData.controller;
        }
        Name = entityData.Name;
        sprite = entityData.sprite;
        Isplayer = entityData.Isplayer;
        ActionList = entityData.ActionList;

    }
    public Entity GettargetEntity()
    {
        return target;
    }
    public void Settarget(Entity target)
    {
       this.target = target;
    }

    public int GetMaxHealth()
    {
        return MaxHealth;
    }

    public string GetName()
    {
        return Name;
    }

    public Sprite GetSprite()
    {
        return sprite;
    }

    public bool GetIsPlayer()
    {
        return Isplayer;
    }

    public bool HasAction(string actionName)
    {
        if(abilities.FindActionName(actionName) == null)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    public void RecieveDamage(int damage)
    {
        CurrentHealth -= damage;

    }

    public IEnumerator PlayAnimation(string name)
    {
        Debug.Log("Starting animation: " + name);

        if (animator == null)
        {
            Debug.LogError("Animator is null!");
            yield break;
        }

        // Trigger the animation
        animator.SetTrigger(name);

        
        yield return new WaitUntil(() =>
            animator.IsInTransition(0)
        );

        Debug.Log("Animation transition completed");

        // Wait for the animation to finish
        yield return new WaitUntil(() =>
            animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f ||
            animator.IsInTransition(0)
        );

        Debug.Log("Animation finished: " + name);
    }
}
