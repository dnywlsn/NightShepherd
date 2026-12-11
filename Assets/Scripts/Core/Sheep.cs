using UnityEngine;

// One sheep. If an enemy takes it, GameManager is told.
public class Sheep : MonoBehaviour
{
    public void Taken()
    {
        AudioManager.PlaySheepLost();
        EffectPool.SpawnPuff(transform.position);
        GameManager.Instance.SheepLost();
        Destroy(gameObject);
    }
}
