using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public InputActionAsset press;

    public static GameInput Instance;

    private string pressedKey;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        foreach (InputActionMap map in press.actionMaps)
        {
            foreach (InputAction action in map.actions)
            {
                action.Enable();
                action.performed += OnPress;
            }
        }
    }

    private void OnDisable()
    {
        foreach (InputActionMap map in press.actionMaps)
        {
            foreach (InputAction action in map.actions)
            {
                action.performed -= OnPress;
                action.Disable();
            }
        }
    }

    private void OnPress(InputAction.CallbackContext context)
    {
        pressedKey = context.control.name;
    }

    public QTEInput GetPress()
    {
        string key = pressedKey;
        pressedKey = null;

        switch (key)
        {
            case "space":
                return QTEInput.Space;

            case "w":
            case "upArrow":
                return QTEInput.Up;

            case "s":
            case "downArrow":
                return QTEInput.Down;

            case "a":
            case "leftArrow":
                return QTEInput.Left;

            case "d":
            case "rightArrow":
                return QTEInput.Right;

            default:
                return QTEInput.none;
        }
    }

    public bool KeyWasPressed()
    {
        foreach (InputActionMap map in press.actionMaps)
        {
            foreach (InputAction action in map.actions)
            {
                if (action.WasPressedThisFrame())
                {
                    return true;
                }
            }
        }

        return false;
    }
}