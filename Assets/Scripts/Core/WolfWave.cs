using UnityEngine;

// The night gets harder: every few seconds one more wolf comes from the edge of the field
// and goes straight for the sheep. The number of extra wolves depends on the level.
public class WolfWave : MonoBehaviour
{
    public float firstDelay = 15f;
    public float interval = 18f;
    public int maxExtra = 2;

    float timer;
    int spawned = 0;
    Wolf template;

    void Start()
    {
        timer = firstDelay;
        template = FindFirstObjectByType<Wolf>();

        if (GameManager.Instance != null && GameManager.Instance.level != null)
        {
            maxExtra = GameManager.Instance.level.number;   // level 1 = 1 extra wolf, level 3 = 3
        }
    }

    void Update()
    {
        if (template == null) return;
        if (GameManager.Instance != null && GameManager.Instance.gameOver) return;
        if (spawned >= maxExtra) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = interval;
        spawned++;

        float x = Random.value < 0.5f ? -9.5f : 9.5f;
        float y = Random.Range(-4f, 4f);
        Wolf w = Instantiate(template, new Vector3(x, y, 0f), Quaternion.identity);
        w.patrolPoints = new Transform[0];
        w.hunter = true;
        EffectPool.SpawnPuff(w.transform.position);
        AudioManager.PlaySheepLost();   // a sound as a warning
    }
}
