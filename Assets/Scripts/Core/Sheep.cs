using UnityEngine;

// One sheep. It walks around a little and follows the shepherd when he is close.
// If an enemy takes it, GameManager is told.
public class Sheep : MonoBehaviour
{
    public float followRadius = 5f;     // sheep hears the shepherd inside this radius
    public float followSpeed = 2f;
    public float wanderSpeed = 0.6f;

    Transform player;
    Vector2 wanderGoal;
    float wanderTimer;

    void Start()
    {
        PlayerController p = FindFirstObjectByType<PlayerController>();
        if (p != null) player = p.transform;
        wanderGoal = transform.position;
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.gameOver) return;

        Vector2 pos = transform.position;

        if (player != null)
        {
            float dist = Vector2.Distance(pos, player.position);
            if (dist < followRadius && dist > 1.8f)
            {
                // follow the shepherd, but stay a bit away from him
                Move(player.position, followSpeed);
                return;
            }
            if (dist <= 1.8f) return;   // close to the shepherd: stay
        }

        // wander
        wanderTimer -= Time.deltaTime;
        if (wanderTimer <= 0f)
        {
            wanderTimer = Random.Range(2f, 4f);
            wanderGoal = pos + Random.insideUnitCircle * 2f;
            wanderGoal.x = Mathf.Clamp(wanderGoal.x, -8.5f, 8.5f);
            wanderGoal.y = Mathf.Clamp(wanderGoal.y, -4.5f, 4.5f);
        }
        if (Vector2.Distance(pos, wanderGoal) > 0.2f) Move(wanderGoal, wanderSpeed);
    }

    void Move(Vector2 goal, float speed)
    {
        Vector2 pos = transform.position;
        Vector2 dir = (goal - pos).normalized;
        transform.position = pos + dir * speed * Time.deltaTime;
    }

    public void Taken()
    {
        AudioManager.PlaySheepLost();
        EffectPool.SpawnPuff(transform.position);
        CameraShake.Shake(0.35f, 0.25f);
        ScreenFlash.Flash(new Color(1f, 0.1f, 0.1f, 0.45f));
        GameManager.Instance.SheepLost();
        Destroy(gameObject);
    }
}
