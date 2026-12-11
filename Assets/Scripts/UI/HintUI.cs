using UnityEngine;
using UnityEngine.UI;

// Shows the "how to play" hint at the start of a level and then fades it out.
public class HintUI : MonoBehaviour
{
    public float showTime = 9f;
    public float fadeTime = 1f;

    CanvasGroup group;
    float timer;

    void Start()
    {
        group = GetComponent<CanvasGroup>();
        timer = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;

        // the hint also goes away if the player taps it
        bool tapped = Input.GetMouseButtonDown(0) && timer > 2f;
        if (tapped) timer = showTime;

        if (timer > showTime)
        {
            group.alpha = 1f - (timer - showTime) / fadeTime;
            if (timer > showTime + fadeTime) gameObject.SetActive(false);
        }
    }
}
