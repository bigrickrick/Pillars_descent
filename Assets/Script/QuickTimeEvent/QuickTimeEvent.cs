using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.PlayerLoop;
public class QuickTimeEvent : MonoBehaviour
{
    public Transform pointA; // Reference to the starting point
    public Transform pointB; // Reference to the ending point
    public RectTransform safeZone;

    public List<TimedInput> InputList;
    [SerializeField] private PointerController Pointer_prefab_Space;
    [SerializeField] private PointerController Pointer_prefab_Up;
    [SerializeField] private PointerController Pointer_prefab_Down;
    [SerializeField] private PointerController Pointer_prefab_Left;
    [SerializeField] private PointerController Pointer_prefab_Right;
    private List<PointerController> spawnedPointers = new List<PointerController>();
    public float KeyCooldown = 0.1f;
    private float KeyPressDelayTime = 0f;
    private bool qteFinished = false;

    private int success = 0;

    public static QuickTimeEvent Instance;
    public void Start()
    {
        Instance = this;
        SetUpPointerType(Pointer_prefab_Space);
        //CreateQuickTime();
    }

    private void SetUpPointerType(PointerController pointer)
    {
        pointer.pointA = pointA;
        pointer.pointB = pointB;
        pointer.safeZone = safeZone;
    }
   

    public IEnumerator CreateQuickTime()
    {
        if (CombatManager.Instance.ReturnIsplayerTurn())
        {
            qteFinished = false;
            this.GetComponent<Canvas>().enabled = true;

            yield return StartCoroutine(CreatePointers(InputList));


            yield return new WaitUntil(() => spawnedPointers.Count == 0);

            GetComponent<Canvas>().enabled = false;
        }
        
    }
    public void ClearPointerList()
    {
        spawnedPointers.Clear();
    }
    public void CopyInputList(List<TimedInput> inputs)
    {
        InputList.Clear();
        InputList.AddRange(inputs);
    }
    public int GetSuccess()
    {
        return success;
    }
    public void ClearSuccess()
    {
        success = 0;
    }
    public void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && Time.time >= KeyPressDelayTime)
        {
            KeyPressDelayTime = Time.time + KeyCooldown;
            CheckSuccess();
        }
        if(spawnedPointers.Count !=0)
        {
            PointerController pointer = spawnedPointers[0];
            if (pointer.transform.position == pointB.position)
            {
                spawnedPointers.RemoveAt(0);
                Destroy(pointer.gameObject);
                Debug.Log("Fail");

            }
        }
        
    }
  

    private IEnumerator CreatePointers(List<TimedInput> inputs)
    {
        foreach (TimedInput timedInput in inputs)
        {
            CreatePointer(timedInput.input);

            yield return new WaitForSeconds(timedInput.delayAfter);
        }

        
    }
    private void CreatePointer(QTEInput input)
    {
        
        PointerController pointerPrefab = null;

        switch (input)
        {
            case QTEInput.Space:
                pointerPrefab = Pointer_prefab_Space;
                break;

            case QTEInput.Up:
                pointerPrefab = Pointer_prefab_Up;
                break;

            case QTEInput.Down:
                pointerPrefab = Pointer_prefab_Down;
                break;

            case QTEInput.Left:
                pointerPrefab = Pointer_prefab_Left;
                break;

            case QTEInput.Right:
                pointerPrefab = Pointer_prefab_Right;
                break;
        }
        if (pointerPrefab == null)
            return;

        PointerController pointer = Instantiate(pointerPrefab, transform);

        spawnedPointers.Add(pointer);
    }
    public bool CheckSuccess()
    {
        if (spawnedPointers.Count == 0)
            return false;

        PointerController pointer = spawnedPointers[0];

        if (pointer == null)
        {
            spawnedPointers.RemoveAt(0);
            return false;
        }

        if (pointer.InSafeZone())
        {
            spawnedPointers.RemoveAt(0);
            Destroy(pointer.gameObject);

            success++;

            Debug.Log("Successful QTE!");

            

            return true;
        }
        

        return false;
    }
}
