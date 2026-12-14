using TMPro;
using UnityEngine;

public class SafeAreaDebug : MonoBehaviour
{
    [SerializeField] private TMP_Text text;

    void Start()
    {
        if (text == null) text = GetComponent<TMP_Text>();
        text.text = $"Screen {Screen.width}x{Screen.height}\nSafe {Screen.safeArea}";
    }
}