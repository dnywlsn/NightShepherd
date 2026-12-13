using UnityEngine;

// Trees, bushes and grass move a little in the wind.
public class Sway : MonoBehaviour
{
    public float angle = 3f;
    public float speed = 1f;
    public float breathe = 0.02f;

    float seed;
    float baseScale;

    void Start()
    {
        seed = Random.Range(0f, 6.28f);
        baseScale = transform.localScale.x;
    }

    void Update()
    {
        float t = Time.time * speed + seed;
        transform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t) * angle);
        float s = baseScale * (1f + Mathf.Sin(t * 0.7f) * breathe);
        transform.localScale = new Vector3(s, s, 1f);
    }
}
