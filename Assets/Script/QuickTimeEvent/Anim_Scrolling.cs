using UnityEngine;
using UnityEngine.UI;

public class Anim_Scrolling : MonoBehaviour
{
    private RawImage image;
    [SerializeField] private float scrollX, scrollY;

    void Start()
    {
       image = GetComponent<RawImage>();
    }

    void Update()
    {
        image.uvRect = new Rect(image.uvRect.position + new Vector2(scrollX,scrollY) * Time.deltaTime, image.uvRect.size);
    }
}
