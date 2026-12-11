using UnityEngine;

// Wolf with 3 states: Patrol, Chase, Attack.
// It runs away from the lantern light.
public class Wolf : MonoBehaviour
{
    public enum State { Patrol, Chase, Attack }

    public EnemyData data;
    public Transform[] patrolPoints;

    State state = State.Patrol;
    int pointIndex = 0;
    float attackTimer = 0f;
    Sheep target;
    Lantern lantern;
    Rigidbody2D rb;

    void Start()
    {
        // own copy of the data, so the level speed does not change the asset
        data = Instantiate(data);
        if (GameManager.Instance != null)
        {
            float m = GameManager.Instance.enemySpeedMultiplier;
            data.patrolSpeed *= m;
            data.chaseSpeed *= m;
            data.fearSpeed *= m;
        }

        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        lantern = FindFirstObjectByType<Lantern>();
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.gameOver)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        attackTimer -= Time.deltaTime;

        // light has the highest priority: run away
        if (IsInLight())
        {
            Vector2 away = (transform.position - lantern.transform.position).normalized;
            rb.linearVelocity = away * data.fearSpeed;
            state = State.Patrol;
            return;
        }

        if (state == State.Patrol) DoPatrol();
        else if (state == State.Chase) DoChase();
        else if (state == State.Attack) DoAttack();
    }

    bool IsInLight()
    {
        if (lantern == null || !lantern.IsOn()) return false;
        float dist = Vector2.Distance(transform.position, lantern.transform.position);
        return dist < lantern.lightRadius;
    }

    void DoPatrol()
    {
        // look for a sheep
        target = FindNearestSheep();
        if (target != null && Vector2.Distance(transform.position, target.transform.position) < data.seeRadius)
        {
            state = State.Chase;
            return;
        }

        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 goal = patrolPoints[pointIndex].position;
        MoveTo(goal, data.patrolSpeed);
        if (Vector2.Distance(transform.position, goal) < 0.2f)
        {
            pointIndex = (pointIndex + 1) % patrolPoints.Length;
        }
    }

    void DoChase()
    {
        if (target == null)
        {
            state = State.Patrol;
            return;
        }

        float dist = Vector2.Distance(transform.position, target.transform.position);
        if (dist > data.seeRadius * 1.5f)
        {
            state = State.Patrol;   // sheep is too far, give up
        }
        else if (dist < data.attackRadius)
        {
            state = State.Attack;
        }
        else
        {
            MoveTo(target.transform.position, data.chaseSpeed);
        }
    }

    void DoAttack()
    {
        rb.linearVelocity = Vector2.zero;
        if (target == null)
        {
            state = State.Patrol;
            return;
        }

        if (attackTimer <= 0f)
        {
            target.Taken();      // sheep is lost
            target = null;
            attackTimer = data.attackCooldown;
            state = State.Patrol;
        }
    }

    void MoveTo(Vector2 goal, float speed)
    {
        Vector2 dir = (goal - (Vector2)transform.position).normalized;
        rb.linearVelocity = dir * speed;
    }

    Sheep FindNearestSheep()
    {
        Sheep[] all = FindObjectsByType<Sheep>(FindObjectsSortMode.None);
        Sheep best = null;
        float bestDist = 9999f;
        foreach (Sheep s in all)
        {
            float d = Vector2.Distance(transform.position, s.transform.position);
            if (d < bestDist)
            {
                bestDist = d;
                best = s;
            }
        }
        return best;
    }
}
