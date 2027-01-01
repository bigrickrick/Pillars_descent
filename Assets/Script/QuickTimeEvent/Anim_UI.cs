using UnityEngine;

public class Anim_UI: MonoBehaviour
{
    [SerializeField] float rotationSpeed;
    [SerializeField] float scaleSpeed;
    [Range(0f,3f)]
    [SerializeField] float scaleSize = 1;
    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        transform.Rotate(0,0,rotationSpeed * Time.deltaTime);

        float wave = Mathf.Sin(Time.time * scaleSpeed * Mathf.PI * 2f);
        float t = (wave + 1f) * 0.5f;
        float multiplier = Mathf.Lerp(1f, scaleSize, t);
        transform.localScale = originalScale * multiplier;
    }

    private void OnDisable()
    {
        transform.localScale = originalScale;
    }
}
