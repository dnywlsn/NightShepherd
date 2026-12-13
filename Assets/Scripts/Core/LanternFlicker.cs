using UnityEngine;

// The lantern glow flickers a little like a real flame.
public class LanternFlicker : MonoBehaviour
{
    public SpriteRenderer glow;
    float baseAlpha = 1f;

    void Start()
    {
        if (glow != null) baseAlpha = glow.color.a;
    }

    void Update()
    {
        if (glow == null) return;
        float f = 0.85f + 0.15f * Mathf.PerlinNoise(Time.time * 6f, 0.3f);
        Color c = glow.color;
        c.a = baseAlpha * f;
        glow.color = c;
    }
}
