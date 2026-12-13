using UnityEngine;

// Moves a UI picture up and down slowly (logo, icons).
public class Bob : MonoBehaviour
{
    public float height = 8f;
    public float speed = 1.5f;
    public float pulse = 0f;

    Vector2 start;
    RectTransform rt;

    void Start()
    {
        rt = GetComponent<RectTransform>();
        start = rt.anchoredPosition;
    }

    void Update()
    {
        rt.anchoredPosition = start + new Vector2(0, Mathf.Sin(Time.unscaledTime * speed) * height);
        if (pulse > 0f)
        {
            float s = 1f + Mathf.Sin(Time.unscaledTime * speed * 2f) * pulse;
            transform.localScale = new Vector3(s, s, 1f);
        }
    }
}
