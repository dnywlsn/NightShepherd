using UnityEngine;

// Level 3 (storm): sometimes the whole screen flashes white like lightning.
public class Lightning : MonoBehaviour
{
    public float minWait = 6f;
    public float maxWait = 12f;

    float timer;

    void Start()
    {
        timer = Random.Range(minWait, maxWait);
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            ScreenFlash.Flash(new Color(0.9f, 0.9f, 1f, 0.5f));
            CameraShake.Shake(0.15f, 0.08f);
            timer = Random.Range(minWait, maxWait);
        }
    }
}
