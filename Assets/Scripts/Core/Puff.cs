using UnityEngine;

// A small effect: a square that grows and fades out, then goes back to the pool.
public class Puff : MonoBehaviour
{
    public float life = 0.5f;

    float timer;
    SpriteRenderer sr;
    Vector3 startScale;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        startScale = transform.localScale;
    }

    void OnEnable()
    {
        timer = life;
        transform.localScale = startScale;
        Color c = sr.color;
        c.a = 1f;
        sr.color = c;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        float t = 1f - timer / life;          // goes from 0 to 1

        transform.localScale = startScale * (1f + t * 2f);
        Color c = sr.color;
        c.a = 1f - t;
        sr.color = c;

        if (timer <= 0f)
        {
            if (EffectPool.Instance != null) EffectPool.Instance.Release(gameObject);
            else Destroy(gameObject);
        }
    }
}
