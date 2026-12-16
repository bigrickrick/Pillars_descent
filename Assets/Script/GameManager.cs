using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public static Entity Hero;

    private void Awake()
    {
        Instance = this;
        Hero = GameObject.FindGameObjectWithTag("Hero").GetComponent<Entity>();
        NotifyAbilityListChange();
    }
    


    public event EventHandler  OnAbilityListChange;

    public event EventHandler OnCombatEncounter;

    public void StartCombat()
    {
        OnCombatEncounter?.Invoke(this,EventArgs.Empty);
    }

    public void NotifyAbilityListChange()
    {
        OnAbilityListChange?.Invoke(this, EventArgs.Empty);
    }

    public void DisableMouse()
    {
        // Completely disables all mouse hardware input
        // Use when its not the players turn.
        InputSystem.DisableDevice(Mouse.current);
    }
    public void EnableMouse()
    {
        // Use when its the players turn.
        InputSystem.EnableDevice(Mouse.current);
    }

}
