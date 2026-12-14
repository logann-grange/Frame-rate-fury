using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [SerializeField] private GameObject[] waves;
    [SerializeField] private float delayBetweenWaves = 1.5f;

    public int currentWave = -1;
    private int enemiesAlive;
    [SerializeField] private GameOverMenu gameOverMenu;

    private void Start()
    {
        // disable all waves and launch the first wave
        foreach (GameObject wave in waves)
            wave.SetActive(false);

        StartNextWave();
    }

    private void StartNextWave()
    {
        currentWave++;

        if (currentWave >= waves.Length)
        {
            Debug.Log("Toutes les vagues sont terminées !");
            gameOverMenu.Open(true);
            return;
        }

        GameObject wave = waves[currentWave];
        wave.SetActive(true);

        // Compte les ennemis de cette vague et s'abonne à leur mort
        Enemy[] enemies = wave.GetComponentsInChildren<Enemy>();
        enemiesAlive = enemies.Length;

        foreach (Enemy enemy in enemies)
            enemy.OnDied += OnEnemyDied;
    }

    private void OnEnemyDied()
    {
        enemiesAlive--;

        if (enemiesAlive <= 0)
            Invoke(nameof(StartNextWave), delayBetweenWaves);
    }
}