using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public Button gameOverButton;
    public PlayerStats playerStats;
    public EnemyType enemyType;
    //public GameObject GameOverScreen;

    private void Start()
    {
       // GameOverScreen.SetActive(false);
    }

    private void Awake()
    {
        gameOverButton.onClick.AddListener(() => OnGameOverButtonClick());
    }
    public void OnGameOverButtonClick()
    {
        playerStats.ResetValues();
        enemyType.ResetValues();
        Time.timeScale = 1f;
        DestroyDontDestroyOnLoadObjects();
        RoundManager.ResetRoundCount();
        RotateAroundCharacter.ResetrotationSpeed();
        SceneManager.LoadScene("StartScreen");
    }

    void DestroyDontDestroyOnLoadObjects()
    {
        GameObject[] dontDestroyOnLoadObjects = GameObject.FindGameObjectsWithTag("DontDestroyOnLoad");
        foreach (GameObject obj in dontDestroyOnLoadObjects)
        {
            Destroy(obj);
        }
    }
    /* public void GameOverScreenOn()
     {
         GameOverScreen.SetActive(true);
     }*/
}
