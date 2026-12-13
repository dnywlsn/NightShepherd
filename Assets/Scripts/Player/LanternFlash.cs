using UnityEngine;
using UnityEngine.UI;

// The Flash button: a big burst of light. All wolves and foxes near the shepherd run away.
// It costs oil and has a cooldown.
public class LanternFlash : MonoBehaviour
{
    public Button button;
    public Text label;
    public Sprite ringSprite;

    public float oilCost = 15f;
    public float cooldown = 8f;
    public float radius = 8f;
    public float scareTime = 3.5f;

    float timer = 0f;
    Lantern lantern;

    void Start()
    {
        lantern = GetComponent<Lantern>();
        if (button != null) button.onClick.AddListener(UseFlash);
    }

    void Update()
    {
        if (timer > 0f) timer -= Time.deltaTime;

        // space key for testing on the laptop
        if (Input.GetKeyDown(KeyCode.Space)) UseFlash();

        bool ready = timer <= 0f && lantern.oil >= oilCost;
        if (button != null) button.interactable = ready;
        if (label != null)
        {
            if (timer > 0f) label.text = Loc.Get("flash") + " " + Mathf.CeilToInt(timer);
            else label.text = Loc.Get("flash");
        }
    }

    public void UseFlash()
    {
        if (GameManager.Instance != null && GameManager.Instance.gameOver) return;
        if (timer > 0f || lantern.oil < oilCost) return;

        timer = cooldown;
        lantern.oil -= oilCost;
        AudioManager.PlayOil();
        CameraShake.Shake(0.2f, 0.12f);
        ScreenFlash.Flash(new Color(1f, 0.95f, 0.6f, 0.35f));

        foreach (Wolf w in FindObjectsByType<Wolf>(FindObjectsSortMode.None))
        {
            if (Vector2.Distance(w.transform.position, transform.position) < radius) w.Scare(scareTime);
        }
        foreach (Fox f in FindObjectsByType<Fox>(FindObjectsSortMode.None))
        {
            if (Vector2.Distance(f.transform.position, transform.position) < radius) f.Scare(scareTime);
        }

        // the light ring that grows
        GameObject ring = new GameObject("FlashRing");
        ring.transform.position = transform.position;
        SpriteRenderer sr = ring.AddComponent<SpriteRenderer>();
        sr.sprite = ringSprite;
        sr.sortingOrder = 70;
        sr.color = new Color(1f, 0.95f, 0.6f, 0.9f);
        Shockwave sw = ring.AddComponent<Shockwave>();
        sw.maxScale = radius * 2f;
    }
}
