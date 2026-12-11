using UnityEngine;
using UnityEngine.EventSystems;

// On-screen joystick for the phone. It appears where the thumb touches the screen.
// This script sits on a transparent image that covers the whole screen.
// The buttons are above it in the Canvas, so they still get their taps.
public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform baseImage;   // the big circle
    public RectTransform knob;        // the small circle
    public float radius = 130f;       // how far the knob can go (in canvas units)

    PlayerController player;
    RectTransform area;
    Vector2 center;

    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        area = GetComponent<RectTransform>();
        baseImage.gameObject.SetActive(false);
        knob.gameObject.SetActive(false);
    }

    public void OnPointerDown(PointerEventData e)
    {
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, e.pressEventCamera, out local);
        center = local;
        baseImage.anchoredPosition = center;
        knob.anchoredPosition = center;
        baseImage.gameObject.SetActive(true);
        knob.gameObject.SetActive(true);
    }

    public void OnDrag(PointerEventData e)
    {
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, e.pressEventCamera, out local);
        Vector2 offset = local - center;
        if (offset.magnitude > radius) offset = offset.normalized * radius;
        knob.anchoredPosition = center + offset;

        if (player != null) player.joystickInput = offset / radius;
    }

    public void OnPointerUp(PointerEventData e)
    {
        baseImage.gameObject.SetActive(false);
        knob.gameObject.SetActive(false);
        if (player != null) player.joystickInput = Vector2.zero;
    }

    void OnDisable()
    {
        if (player != null) player.joystickInput = Vector2.zero;
    }
}
