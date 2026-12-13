using UnityEngine;

// A ring that grows fast and fades out, then destroys itself.
public class Shockwave : MonoBehaviour
{
    public float maxScale = 10f;
    public float life = 0.6f;

    float timer;
    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        timer += Time.deltaTime;
        float t = timer / life;
        float s = Mathf.Lerp(0.5f, maxScale, t);
        transform.localScale = new Vector3(s, s, 1f);

        Color c = sr.color;
        c.a = 1f - t;
        sr.color = c;

        if (t >= 1f) Destroy(gameObject);
    }
}
