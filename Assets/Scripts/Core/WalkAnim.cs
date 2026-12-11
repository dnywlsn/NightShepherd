using UnityEngine;

// Makes a sprite feel alive without real animations:
// - rotateToMove: the animal turns its head where it runs (the pictures look up)
// - wobble: small tilt and squash while moving
// - idlePulse: slow breathing when it stands (sheep, oil cans)
public class WalkAnim : MonoBehaviour
{
    public bool rotateToMove = false;
    public bool wobble = true;
    public float idlePulse = 0f;

    Vector3 baseScale;
    Vector3 lastPos;
    Vector3 vel;       // smoothed speed, because physics moves in steps
    float phase;
    float angle;

    void Start()
    {
        baseScale = transform.localScale;
        lastPos = transform.position;
        phase = Random.value * 6.28f;
        angle = transform.eulerAngles.z;   // keep the start rotation (menu scene)

        // the physics must not spin the sprite
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.freezeRotation = true;
    }

    void LateUpdate()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;

        Vector3 raw = (transform.position - lastPos) / dt;
        lastPos = transform.position;
        vel = Vector3.Lerp(vel, raw, 12f * dt);
        Vector3 d = vel;
        float speed = vel.magnitude;
        bool moving = speed > 0.3f;

        float scaleMul = 1f;
        float tilt = 0f;

        if (moving)
        {
            phase += dt * (6f + speed * 2f);
            if (wobble)
            {
                scaleMul = 1f + 0.06f * Mathf.Sin(phase * 2f);
                tilt = 6f * Mathf.Sin(phase);
            }
            if (rotateToMove)
            {
                angle = Mathf.MoveTowardsAngle(angle, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg - 90f, 600f * dt);
                tilt = 0f;
            }
        }
        else if (idlePulse > 0f)
        {
            phase += dt * 3f;
            scaleMul = 1f + idlePulse * Mathf.Sin(phase);
        }

        transform.localScale = baseScale * scaleMul;
        transform.rotation = Quaternion.Euler(0f, 0f, angle + tilt);
    }
}
