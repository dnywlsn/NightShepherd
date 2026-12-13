using UnityEngine;

// A window or button that jumps in when it appears (small -> a bit too big -> normal).
public class PopIn : MonoBehaviour
{
    public float duration = 0.35f;
    public float delay = 0f;

    float t;

    void OnEnable()
    {
        t = -delay;
        transform.localScale = Vector3.zero;
    }

    void Update()
    {
        t += Time.unscaledDeltaTime;
        if (t < 0f) return;

        float k = Mathf.Clamp01(t / duration);
        // simple overshoot
        float s = 1f + 2.7f * Mathf.Pow(k - 1f, 3f) + 1.7f * Mathf.Pow(k - 1f, 2f);
        transform.localScale = new Vector3(s, s, 1f);

        if (k >= 1f)
        {
            transform.localScale = Vector3.one;
            enabled = false;
        }
    }
}
