using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPause : MonoBehaviour
{

    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject optionMenu;
    [SerializeField] private bool pauseGameWhenOpen = true;
    [SerializeField] private EntitySpawner entitySpawner;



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

    public void OpenOptionMenu()
    {
        pauseMenu.SetActive(false);
        optionMenu.SetActive(true);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void ReturnToPauseMenu()
    {
        optionMenu.SetActive(false);
        pauseMenu.SetActive(true);
    }

    public void TestPerformances()
    {
        entitySpawner.SpawnEntity();
    }
}

