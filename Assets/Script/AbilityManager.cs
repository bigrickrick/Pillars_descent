using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class AbilityManager : MonoBehaviour
{
    [SerializeField] private List<Action> actions;
    public static AbilityManager instance;
    private Entity parent;

    private Action SelectedAction;

    public void Start()
    {
        instance = this;
    }
    public void Initialize(Entity entity)
    {
        parent = entity;
    }
    public void SelectAction(string actionName)
    {
        foreach (Action action in actions)
        {
            if (action.name == actionName)
            {
                //StartCoroutine(action.Active(parent));
                
                SelectedAction = action;
                CombatManager.Instance.SetPlayerHasActed();
                return;
            }
        }
    }
    public Action ReturnSelectedAction()
    {
        return SelectedAction;
    }
    
    public string FindActionName(string actionName)
    {
        foreach (Action action in actions)
        {
            if (action.name == actionName)
            {
                return action.name;
            }
        }

        return null;
    }

    public List<Action> GetActions()
    {
        return actions;
    }
}