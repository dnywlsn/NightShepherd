using UnityEngine;
using UnityEngine.UI;

// Put this on a Text. It shows the translation of "key" and updates when the language changes.
[RequireComponent(typeof(Text))]
public class LocText : MonoBehaviour
{
    public string key;
    Text label;

    void OnEnable()
    {
        label = GetComponent<Text>();
        Refresh();
        Loc.OnChanged += Refresh;
    }

    void OnDisable()
    {
        Loc.OnChanged -= Refresh;
    }

    void Refresh()
    {
        label.text = Loc.Get(key);
    }
}
