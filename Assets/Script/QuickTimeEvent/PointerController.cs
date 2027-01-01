using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Unity.VisualScripting;
using RoamMoon.SimpleOutline;



public class PointerController : MonoBehaviour
{
    public Transform pointA; // Reference to the starting point
    public Transform pointB; // Reference to the ending point
    public RectTransform safeZone; // Reference to the safe zone RectTransform
    public float moveSpeed = 1200f; // Speed of the pointer movement

    private float direction = 1f; // 1 for moving towards B, -1 for moving towards 
    public RectTransform pointerTransform;
    private Vector3 targetPosition;

    public QTEInput input;
    private RectTransform hitboxVisual;

    void Start()
    {
        pointerTransform = GetComponent<RectTransform>();
        pointerTransform.position = pointA.position;

        targetPosition = pointB.position;

        moveSpeed = 1200f;
        if (this.GetComponent<SpriteOutlineEffect>() == null)
        {
            this.AddComponent<SpriteOutlineEffect>();
        }
    }

    void Update()
    {
        // Move the pointer towards the target position
        pointerTransform.position = Vector3.MoveTowards(pointerTransform.position, targetPosition, moveSpeed * Time.deltaTime);
        //Make the pointer red to check the buffer of the safezone. Use only for testing
        if (InSafeZone())
        {

           MakePointerRedFailure();
        }
        

    }
    public void ToggleOutlineEntity()
    {
        SpriteOutlineEffect outline = GetComponent<SpriteOutlineEffect>();
        outline.enabled = true;
    }
    public float extraWidth = 1f;

    //Later add something to check if its the correct input
    public bool InSafeZone()
    {
        Vector3 pointerLocalPosition =
            safeZone.InverseTransformPoint(pointerTransform.position);

        return Mathf.Abs(pointerLocalPosition.x) <=
               (safeZone.rect.width / 2f) + extraWidth;
    }

    public void MakePointerRedFailure()
    {
        gameObject.GetComponent<Image>().color = Color.red;
        //Debug.Log("Pointer turn red");
    }


}
