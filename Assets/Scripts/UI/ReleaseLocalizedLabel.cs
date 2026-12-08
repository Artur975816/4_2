using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ReleaseLocalizedLabel : MonoBehaviour
{
    Text legacy;
    TMP_Text tmp;
    string key;

    public void Set(Text text, string value) { legacy = text; key = value; Refresh(); }
    public void Set(TMP_Text text, string value) { tmp = text; key = value; Refresh(); }
    void OnEnable() { ReleaseLanguage.Changed += Refresh; Refresh(); }
    void OnDisable() => ReleaseLanguage.Changed -= Refresh;
    void Refresh()
    {
        if (key == null) return;
        if (legacy != null) legacy.text = ReleaseLanguage.Get(key);
        if (tmp != null) tmp.text = ReleaseLanguage.Get(key);
    }
}
