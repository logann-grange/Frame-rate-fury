using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] public Image healthBar;
    //[SerializeField] public GameObject player;
    [SerializeField] public Player player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (healthBar != null)
        {
            //Debug.Log($"remplissage de vie : {player.Hp / player.HpMax}");
            healthBar.fillAmount = (float)player.Hp / player.HpMax;
        }
    }
}
