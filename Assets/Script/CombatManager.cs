using NUnit.Framework;
using RoamMoon.SimpleOutline;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
    private float SegmentDelay = 0.5f;

    
    private void Start()
    {
        Instance = this;
        SetUpField();
        SetTargets();
        SetUpTurns();
        currententity = TurnOrder[CurrentTurn];
        Debug.Log("Begin combat");
        StartCoroutine(DoTurn());
        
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

            yield return new WaitForSeconds(SegmentDelay);
            currententity.GettargetEntity().GetComponent<SpriteOutlineEffect>().enabled = false;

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
            currententity.GettargetEntity().GetComponent<SpriteOutlineEffect>().enabled = false;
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

        int index = Random.Range(0, actions.Count);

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
