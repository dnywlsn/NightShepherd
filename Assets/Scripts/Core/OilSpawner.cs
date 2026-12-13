using UnityEngine;

// New oil cans appear on the field from time to time, so the player always has a reason to run.
public class OilSpawner : MonoBehaviour
{
    public float interval = 12f;
    public int maxCans = 2;

    float timer;
    OilCan template;

    void Start()
    {
        timer = interval;
        OilCan first = FindFirstObjectByType<OilCan>();
        if (first != null)
        {
            // a hidden copy that we use for new cans
            template = Instantiate(first);
            template.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (template == null) return;
        if (GameManager.Instance != null && GameManager.Instance.gameOver) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = interval;

        if (FindObjectsByType<OilCan>(FindObjectsSortMode.None).Length >= maxCans) return;

        Vector3 pos = new Vector3(Random.Range(-7.5f, 7.5f), Random.Range(-3.8f, 3.8f), 0f);
        OilCan can = Instantiate(template, pos, Quaternion.identity);
        can.gameObject.SetActive(true);
        EffectPool.SpawnPuff(pos);
    }
}
