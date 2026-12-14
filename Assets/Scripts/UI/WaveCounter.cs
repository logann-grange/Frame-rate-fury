using UnityEngine;
using TMPro;
using System;

public class WaveCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text waveCounter;
    [SerializeField] private WaveManager waveManager;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (waveCounter == null)
        {
            waveCounter = GetComponent<TMP_Text>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        waveCounter.text = $"Vague {waveManager.currentWave + 1}";
    }
}
