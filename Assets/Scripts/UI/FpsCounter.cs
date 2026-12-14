using TMPro;
using UnityEngine;

public class FpsCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text fpsText;
    [SerializeField] private float refreshInterval = 0.5f;

    private float elapsedTime;
    private int frameCount;

    private void Awake()
    {
        if (fpsText == null)
        {
            fpsText = GetComponent<TMP_Text>();
        }
    }

    private void Update()
    {
        elapsedTime += Time.unscaledDeltaTime;
        frameCount++;

        if (elapsedTime >= refreshInterval)
        {
            int fps = Mathf.RoundToInt(frameCount / elapsedTime);
            fpsText.text = $"{fps} FPS";

            elapsedTime = 0f;
            frameCount = 0;
        }
    }
}
