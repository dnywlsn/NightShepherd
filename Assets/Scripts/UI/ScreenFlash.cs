using UnityEngine;
using UnityEngine.UI;

// A colored flash over the whole screen that fades out (red when a sheep is lost).
[RequireComponent(typeof(Image))]
public class ScreenFlash : MonoBehaviour
{
    public static ScreenFlash Instance;

    Image img;
    float alpha;

    void Awake()
    {
        Instance = this;
        img = GetComponent<Image>();
        img.raycastTarget = false;
        img.color = new Color(1f, 0.1f, 0.1f, 0f);
    }

    public static void Flash(Color color)
    {
        if (Instance == null) return;
        Instance.img.color = color;
        Instance.alpha = color.a;
    }

    void Update()
    {
        if (alpha <= 0f) return;
        alpha -= Time.unscaledDeltaTime * 1.5f;
        if (alpha < 0f) alpha = 0f;
        Color c = img.color;
        c.a = alpha;
        img.color = c;
    }
}
