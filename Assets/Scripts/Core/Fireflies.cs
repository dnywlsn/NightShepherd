using UnityEngine;

// Little glowing fireflies that float around the screen at night.
public class Fireflies : MonoBehaviour
{
    public Sprite sprite;
    public int count = 18;
    public Vector2 area = new Vector2(22f, 12f);

    Transform[] bugs;
    SpriteRenderer[] renders;
    Vector2[] start;
    float[] speed;
    float[] phase;

    void Start()
    {
        bugs = new Transform[count];
        renders = new SpriteRenderer[count];
        start = new Vector2[count];
        speed = new float[count];
        phase = new float[count];

        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("Firefly" + i);
            go.transform.SetParent(transform, false);
            float s = Random.Range(0.25f, 0.5f);
            go.transform.localScale = new Vector3(s, s, 1f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 60;

            bugs[i] = go.transform;
            renders[i] = sr;
            start[i] = new Vector2(Random.Range(-area.x / 2f, area.x / 2f), Random.Range(-area.y / 2f, area.y / 2f));
            speed[i] = Random.Range(0.2f, 0.6f);
            phase[i] = Random.Range(0f, 6.28f);
        }
    }

    void Update()
    {
        for (int i = 0; i < count; i++)
        {
            float t = Time.time * speed[i] + phase[i];
            float x = start[i].x + Mathf.Sin(t) * 1.2f;
            float y = start[i].y + Mathf.Cos(t * 1.3f) * 0.9f;
            bugs[i].position = new Vector3(x, y, 0f);

            float a = 0.25f + 0.75f * Mathf.Abs(Mathf.Sin(Time.time * 1.5f + phase[i]));
            renders[i].color = new Color(1f, 1f, 1f, a);
        }
    }
}
