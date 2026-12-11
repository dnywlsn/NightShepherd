using UnityEngine;

// The lantern: light scares wolves, but oil runs out.
public class Lantern : MonoBehaviour
{
    public float maxOil = 100f;
    public float oil = 100f;
    public float drainPerSecond = 3f;
    public float lightRadius = 3f;

    public bool IsOn()
    {
        return oil > 0f;
    }

    void Update()
    {
        if (oil > 0f)
        {
            oil -= drainPerSecond * Time.deltaTime;
            if (oil < 0f) oil = 0f;
        }
    }

    public void AddOil(float amount)
    {
        oil += amount;
        if (oil > maxOil) oil = maxOil;
    }

    // so the radius can be seen in the editor
    void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, lightRadius);
    }
}
