using UnityEngine;

// Makes the night dark with a bright circle around the lantern.
// The circle has the same size as lantern.lightRadius, so the player can SEE
// where wolves and foxes get scared. When the oil runs low the light flickers,
// when the oil is gone the circle gets tiny. At dawn the night gets lighter.
public class NightOverlay : MonoBehaviour
{
    public SpriteRenderer darkness;   // big picture, dark with a hole in the middle
    public SpriteRenderer glow;       // warm soft circle under the animals

    // used only when there is no Lantern in the scene (main menu)
    public Transform follow;
    public float fixedRadius = 3f;

    // in darkness.png the middle of the soft edge is at 0.08 of the half width
    const float EdgeFraction = 0.08f;

    Lantern lantern;
    float radius;
    float baseDarkAlpha;

    void Start()
    {
        lantern = FindFirstObjectByType<Lantern>();
        if (lantern != null) radius = lantern.lightRadius;
        else radius = fixedRadius;
        baseDarkAlpha = darkness.color.a;
    }

    void LateUpdate()
    {
        float target = fixedRadius;
        Vector3 pos = transform.position;
        float flicker = 1f + 0.03f * Mathf.Sin(Time.time * 13f);

        if (lantern != null)
        {
            pos = lantern.transform.position;
            if (lantern.IsOn())
            {
                target = lantern.lightRadius;
                // low oil: the light blinks
                float frac = lantern.oil / lantern.maxOil;
                if (frac < 0.25f) flicker += 0.12f * Mathf.Sin(Time.time * 30f) * (1f - frac * 4f);
            }
            else
            {
                target = lantern.lightRadius * 0.3f;   // lantern is out
            }
        }
        else if (follow != null)
        {
            pos = follow.position;
        }

        radius = Mathf.Lerp(radius, target, Time.deltaTime * 6f);
        float r = radius * flicker;
        pos.z = 0f;

        // darkness: scale so that the edge of the hole is at distance r
        float halfWidth = r / EdgeFraction;
        float spriteHalf = darkness.sprite.bounds.extents.x;
        darkness.transform.position = pos;
        darkness.transform.localScale = Vector3.one * (halfWidth / spriteHalf);

        // glow is a bit bigger than the real radius
        float glowScale = r * 1.15f / glow.sprite.bounds.extents.x;
        glow.transform.position = pos;
        glow.transform.localScale = Vector3.one * glowScale;

        // dawn: the dark gets lighter while the night ends, and goes away on a win
        float alphaMul = 1f;
        GameManager gm = GameManager.Instance;
        if (gm != null && gm.nightLength > 0f)
        {
            float progress = 1f - gm.timeLeft / gm.nightLength;
            alphaMul = Mathf.Lerp(1f, 0.6f, progress * progress);
            if (gm.gameOver && gm.won) alphaMul = 0f;
        }
        Color c = darkness.color;
        c.a = Mathf.Lerp(c.a, baseDarkAlpha * alphaMul, Time.deltaTime * 2f);
        darkness.color = c;

        Color g = glow.color;
        g.a = (lantern != null && !lantern.IsOn()) ? 0f : 1f;
        glow.color = g;
    }
}
