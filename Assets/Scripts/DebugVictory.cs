using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DebugVictory : MonoBehaviour
{
    [SerializeField] float vicotrySize = 3;
    [SerializeField] GameObject victoryText;
    [SerializeField] Organism targetOrganism;

    void Awake()
    {
        victoryText.SetActive(false);
    }

    void Update()
    {
        if(targetOrganism.GetOrganismSize() >= vicotrySize)
        {
            victoryText.SetActive(true);
        }
    }

    public void ResetLevel()
    {
        SceneManager.LoadScene(0);
    }
}
