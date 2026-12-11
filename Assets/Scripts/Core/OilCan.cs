using UnityEngine;

// Pick up to refill the lantern.
public class OilCan : MonoBehaviour
{
    public float oilAmount = 30f;

    void OnTriggerEnter2D(Collider2D other)
    {
        Lantern lantern = other.GetComponentInChildren<Lantern>();
        if (lantern == null) lantern = other.GetComponentInParent<Lantern>();
        if (lantern != null)
        {
            lantern.AddOil(oilAmount);
            AudioManager.PlayOil();
            EffectPool.SpawnPuff(transform.position);
            Destroy(gameObject);
        }
    }
}
