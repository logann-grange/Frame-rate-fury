using UnityEngine;

public class MenuPause : MonoBehaviour
{

    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private bool pauseGameWhenOpen = true;

    private void Update()
    {

    }

    public void Toggle()
    {
        bool open = !pauseMenu.activeSelf;
        pauseMenu.SetActive(open);

        if (pauseGameWhenOpen)
            Time.timeScale = open ? 0f : 1f;
    }


    public void ReturnToMainMenu()
    {
        // Time.timeScale = 1f;
        Time.timeScale = 1f;
        Application.Quit(); // a modifier
    }
}

