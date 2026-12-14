using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
    [SerializeField] private GameObject gameOverMenu;
    [SerializeField] private GameObject victoryImage;
    [SerializeField] private GameObject defeatImage;
    [SerializeField] private Player player;
    [SerializeField] private bool pauseGameWhenOpen = true;
    [SerializeField] private float openDelay = 2f;
    [SerializeField] private Score score;
    [SerializeField] private TMP_Text finalScoreText;
    private bool isOpening;

    void Start()
    {
        gameOverMenu.SetActive(false);

        if (player != null)
            player.OnDied += HandlePlayerDied;
    }

    private void OnDestroy()
    {
        if (player != null)
            player.OnDied -= HandlePlayerDied;
    }

    private void HandlePlayerDied() => Open(false);

    public void Open(bool hasWon)
    {
        if (isOpening) return;
        StartCoroutine(OpenAfterDelay(hasWon));
    }

    private IEnumerator OpenAfterDelay(bool hasWon)
    {
        isOpening = true;

        yield return new WaitForSeconds(openDelay);

        victoryImage.SetActive(hasWon);
        defeatImage.SetActive(!hasWon);
        if (score != null && finalScoreText != null)
            finalScoreText.text = score.score.ToString();
        gameOverMenu.SetActive(true);

        if (pauseGameWhenOpen)
            Time.timeScale = 0f;

        isOpening = false;
    }

    public void Toggle()
    {
        bool open = !gameOverMenu.activeSelf;
        gameOverMenu.SetActive(open);

        if (pauseGameWhenOpen)
            Time.timeScale = open ? 0f : 1f;
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void Replay()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }
}