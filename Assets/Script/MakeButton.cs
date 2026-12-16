using UnityEngine;
using UnityEngine.UI;

public class MakeButton : MonoBehaviour
{
    [SerializeField]
    private bool physical;

    private Entity Hero;

    private void Start()
    {
        string temp = gameObject.name;
        gameObject.GetComponent<Button>().onClick.AddListener(() => AttachCallback(temp));
        Hero = GameObject.FindGameObjectWithTag("Hero").GetComponent<Entity>();
    }

    public void AttachCallback(string btn)
    {
        if (Hero.HasAction(btn))
        {
            Hero.abilities.SelectAction(btn);
        }
        else
        {
            Debug.LogError("Action not found");
        }
    }
}
