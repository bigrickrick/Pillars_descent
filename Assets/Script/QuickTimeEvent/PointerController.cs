using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class PointerController : MonoBehaviour
{
    public Transform pointA; // Reference to the starting point
    public Transform pointB; // Reference to the ending point
    public RectTransform safeZone; // Reference to the safe zone RectTransform
    public float moveSpeed = 100f; // Speed of the pointer movement

    private float direction = 1f; // 1 for moving towards B, -1 for moving towards 
    public RectTransform pointerTransform;
    private Vector3 targetPosition;

    void Start()
    {
        pointerTransform = GetComponent<RectTransform>();
        pointerTransform.position = pointA.position;
        
        targetPosition = pointB.position;
    }

    void Update()
    {
        // Move the pointer towards the target position
        pointerTransform.position = Vector3.MoveTowards(pointerTransform.position, targetPosition, moveSpeed * Time.deltaTime);

        

    }
    public float extraWidth = 6f;

    //Later add something to check if its the correct input
    public bool InSafeZone()
    {
        Vector3[] safeCorners = new Vector3[4];
        safeZone.GetWorldCorners(safeCorners);

        float safeLeft = safeCorners[0].x - extraWidth;
        float safeRight = safeCorners[3].x + extraWidth;

        float pointerX = pointerTransform.position.x;

        return pointerX >= safeLeft && pointerX <= safeRight;
    }

    public void MakePointerRedFailure()
    {
        gameObject.GetComponent<Image>().color = Color.red;
    }
}
