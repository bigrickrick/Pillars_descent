using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatManager : MonoBehaviour
{
    public Entity Enemy;
    public Entity Hero;

    public static CombatManager Instance;

    public Transform SideA;
    public Transform SideB;
    private List<Entity> TurnOrder = new List<Entity>();
    private bool IsPlayerTurn = false;
    private int CurrentTurn = 0;
    private Entity currententity;
    private bool playerHasActed;
    private void Start()
    {
        Instance = this;
        SetUpField();
       
        currententity = TurnOrder[CurrentTurn];
        Debug.Log("Begin combat");
        StartCoroutine(DoTurn());
        
    }

    public void SetUpField()
    {
        Enemy.transform.position = SideA.position;
        Hero.transform.position = SideB.position;
        Hero.Settarget(Enemy);
        Enemy.Settarget(Hero);
        TurnOrder.Add(Hero);
        TurnOrder.Add(Enemy);
        //Get data 
        
    }
    private IEnumerator DoTurn()
    {
        if (!currententity.GetIsPlayer())
        {
            GameManager.Instance.DisableMouse();

            Debug.Log(currententity.GetName() + " turn!");
            Debug.Log(currententity.GetName() + " does something!");
            yield return StartCoroutine(ReturnRandomAction(GetActions(currententity)).Active(currententity));
            NextTurn();
        }
        else
        {
            Debug.Log("Player turn!");
            IsPlayerTurn = true;
            GameManager.Instance.EnableMouse();

            // Wait until the player does something
            yield return new WaitUntil(() => playerHasActed);
            yield return StartCoroutine(AbilityManager.instance.ReturnSelectedAction().Active(currententity));


            playerHasActed = false;
            IsPlayerTurn = false;

            NextTurn();
        }
    }

    
    public void SetPlayerHasActed()
    {
        playerHasActed = true;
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
    public void EndCombat()
    {
        //Ends combat and goes to 
    }
}
