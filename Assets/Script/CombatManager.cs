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
    private bool EntityHasActed;

    //Delay in between most segments 
    private float SegmentDelay = 0.5f;

    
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

            yield return new WaitForSeconds(SegmentDelay);

            NextTurn();
        }
        else
        {
            Debug.Log(currententity.GetName() + " turn!");
            IsPlayerTurn = true;
            GameManager.Instance.EnableMouse();

            // Wait until the player does something
            yield return new WaitUntil(() => EntityHasActed);
            yield return StartCoroutine(AbilityManager.instance.ReturnSelectedAction().Active(currententity));

            yield return new WaitForSeconds(SegmentDelay);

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
    public void EndCombat()
    {
        //Ends combat and goes to exploration or something 
    }
}
