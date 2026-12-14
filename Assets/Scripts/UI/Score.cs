using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    public TMP_Text scoreDisplay;
    public int score = 0;

    void Awake()
    {
        if (scoreDisplay == null)
            scoreDisplay = GetComponent<TMP_Text>();
    }

    public void GainScore(int addedPoints)
    {
        score += addedPoints;
        scoreDisplay.text = score.ToString();
    }
}