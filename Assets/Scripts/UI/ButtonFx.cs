using UnityEngine;
using UnityEngine.EventSystems;

// Button animation: gets bigger when touched, small pulse when idle.
public class ButtonFx : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public bool pulse = false;

    bool pressed;
    float seed;

    void Start()
    {
        seed = Random.Range(0f, 6f);
    }

    public void OnPointerDown(PointerEventData e) { pressed = true; }
    public void OnPointerUp(PointerEventData e) { pressed = false; }

    void OnDisable() { pressed = false; }

    void Update()
    {
        float target = 1f;
        if (pressed) target = 0.92f;
        else if (pulse) target = 1f + 0.04f * Mathf.Sin(Time.unscaledTime * 3f + seed);

        float s = Mathf.Lerp(transform.localScale.x, target, Time.unscaledDeltaTime * 14f);
        transform.localScale = new Vector3(s, s, 1f);
    }
}
