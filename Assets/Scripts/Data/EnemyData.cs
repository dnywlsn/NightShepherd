using UnityEngine;

// All numbers of one enemy type live here, so we can change them
// in the Inspector without touching the code.
[CreateAssetMenu(fileName = "EnemyData", menuName = "NightShepherd/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string enemyName = "Wolf";

    public float patrolSpeed = 1.5f;
    public float chaseSpeed = 3f;
    public float seeRadius = 6f;     // enemy notices a sheep inside this radius
    public float attackRadius = 0.7f; // close enough to bite
    public float attackCooldown = 1.5f;

    public float fearSpeed = 3.5f;    // speed when running away from the light
}
