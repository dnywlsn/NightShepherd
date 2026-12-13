using UnityEngine;

// Shakes the camera for a short time (when a sheep is lost, or on the flash).
public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;

    float timer;
    float power;
    Vector3 startPos;

    void Awake()
    {
        Instance = this;
        startPos = transform.position;
    }

    public static void Shake(float seconds, float strength)
    {
        if (Instance == null) return;
        Instance.timer = seconds;
        Instance.power = strength;
    }

    void LateUpdate()
    {
        if (timer > 0f)
        {
            timer -= Time.deltaTime;
            Vector2 r = Random.insideUnitCircle * power;
            transform.position = startPos + new Vector3(r.x, r.y, 0f);
        }
        else
        {
            transform.position = startPos;
        }
    }
}
