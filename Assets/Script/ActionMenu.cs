using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class ActionMenu : MonoBehaviour
{
    public List<MakeButton> Button_list;
    public GameObject bar;
    private Entity entity;
    public void Awake()
    {
        Button_list = new List<MakeButton>();
        entity = GameManager.Hero;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnAbilityListChange += Instance_OnAbilityListChange;
            GameManager.Instance.NotifyAbilityListChange();
        }
       

    }
  

    private void Instance_OnAbilityListChange(object sender, System.EventArgs e)
    {
        UpdateButtonList();
        UpdateActionBar();
        
    }

    
    public void UpdateButtonList()
    {
        foreach(Action action in entity.abilities.GetActions())
        {
            if (!Button_list.Contains(action.Icon)){
                Button_list.Add(action.Icon);
            }
        }
    }
    public void UpdateActionBar()
    {
        foreach (MakeButton button in Button_list)
        {
            bool alreadyExists = false;

            foreach (Transform child in bar.transform)
            {
                if (child.name == button.gameObject.name)
                {
                    alreadyExists = true;
                    break;
                }
            }

            if (!alreadyExists)
            {
                GameObject newButton = Instantiate(button.gameObject, bar.transform);
                newButton.name = button.gameObject.name;
            }
        }
    }
}
