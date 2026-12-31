using NUnit.Framework;
using RoamMoon.SimpleOutline;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class CombatManager : MonoBehaviour
{
    public List<Entity> EnemyList;
    public List<Entity> HeroList;

    public static CombatManager Instance;

    public List<Transform> SideA;
    public List<Transform> SideB;
    private List<Entity> TurnOrder = new List<Entity>();
    private bool IsPlayerTurn = false;
    private int CurrentTurn = 0;
    private Entity currententity;
    private bool EntityHasActed;

    //Delay in between most segments 
    private float SegmentDelay = 1.5f;

    //Event when an entity
    public event EventHandler OnEntityDeath;


    private void Start()
    {
        Instance = this;
        SetUpField();
        SetTargets();
        SetUpTurns();
        currententity = TurnOrder[CurrentTurn];
        OnEntityDeath += CombatManager_OnEntityDeath;
        Debug.Log("Begin combat");
        StartCoroutine(DoTurn());
        
    }

    //Is called when an entity dies and starts a coroutine
    private void CombatManager_OnEntityDeath(object sender, EventArgs e)
    {
        Entity deadEntity = sender as Entity;

        if (deadEntity == null)
            return;

        StartCoroutine(HandleEntityDeath(deadEntity));
    }

    //Coroutine that while play the entity death animation as well as removing the entity from the fight.
    private IEnumerator HandleEntityDeath(Entity deadEntity)
    {
        Debug.Log(deadEntity.GetName() + " has died!");
        yield return deadEntity.PlayAnimation("Damaged");
        //yield return new WaitForSeconds(0.5f);

        TurnOrder.Remove(deadEntity);

        if (deadEntity.GetIsPlayer())
            HeroList.Remove(deadEntity);
        else
            EnemyList.Remove(deadEntity);

        Destroy(deadEntity.gameObject);
    }

    public void EntityHasDied(Entity entity)
    {
        OnEntityDeath?.Invoke(entity, EventArgs.Empty);
    }
    private IEnumerator DoTurn()
    {
        if (!currententity.GetIsPlayer())
        {
            GameManager.Instance.DisableMouse();

            currententity.GettargetEntity().GetComponent<SpriteOutlineEffect>().enabled = true;
            Debug.Log(currententity.GetName() + " turn!");
            Debug.Log(currententity.GetName() + " does something!");

            yield return StartCoroutine(ReturnRandomAction(GetActions(currententity)).Active(currententity));
            //Add somthing that continues the rest of the code only if all animations have finish

            yield return StartCoroutine(currententity.WaitUntilIdle());
            yield return new WaitForSeconds(SegmentDelay);
            currententity.GettargetEntity().ToggleOutlineEntity();

            NextTurn();
        }
        else
        {
            Debug.Log(currententity.GetName() + " turn!");
            IsPlayerTurn = true;
            GameManager.Instance.EnableMouse();

            // Wait until the player does something
            yield return new WaitUntil(() => EntityHasActed);
            currententity.GettargetEntity().GetComponent<SpriteOutlineEffect>().enabled = true;
            yield return StartCoroutine(AbilityManager.instance.ReturnSelectedAction().Active(currententity));

            yield return new WaitForSeconds(SegmentDelay);
            currententity.GettargetEntity().ToggleOutlineEntity();
            EntityHasActed = false;
            IsPlayerTurn = false;

            NextTurn();
        }
    }

    
    public void SetPlayerHasActed()
    {
        EntityHasActed = true;
    }
    public bool ReturnIsplayerTurn()
    {
        return IsPlayerTurn;
    }
    public void NextTurn()
    {
        CurrentTurn++;
        if(CurrentTurn >= TurnOrder.Count)
        {
            CurrentTurn = 0;
        }
        currententity = TurnOrder[CurrentTurn];
        StartCoroutine(DoTurn());
    }
    public List<Action> GetActions(Entity entity)
    {
        return entity.ActionList;
    }
    public Action ReturnRandomAction(List<Action> actions)
    {
        if (actions == null || actions.Count == 0)
            return null;

        int index = UnityEngine.Random.Range(0, actions.Count);

        return actions[index];
    }

    //Add each enity in the turn order
    private void SetUpTurns()
    {
        foreach (Entity hero in HeroList)
        {
            TurnOrder.Add(hero);

        }
        foreach (Entity enemy in EnemyList)
        {
            TurnOrder.Add(enemy);
        }


    }
    //Put each target in a place in the battle field
    private void SetUpField()
    {
        int i = 0;
        foreach (Entity enemy in EnemyList)
        {
            enemy.transform.position = SideA[i].position;

            ++i;
        }

        i = 0;
        foreach (Entity hero in HeroList)
        {
            hero.transform.position = SideB[i].position;
            ++i;
        }


    }
    //Gives each entity a starting target
    private void SetTargets()
    {
        int i = 0;
        foreach (Entity enemy in EnemyList)
        {
            if (i >= HeroList.Count)
            {
                i = 0;
            }
            enemy.Settarget(HeroList[i]);
            ++i;

        }
        i = 0;
        foreach (Entity hero in HeroList)
        {
            if (i >= EnemyList.Count)
            {
                i = 0;
            }
            hero.Settarget(EnemyList[i]);
            ++i;

        }
    }
    public void EndCombat()
    {
        //Ends combat and goes to exploration or something 


    }
}
