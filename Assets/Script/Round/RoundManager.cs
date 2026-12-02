using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoundManager : MonoBehaviour
{
    [SerializeField]private float roundDuration = 120f; // Round süresi
    [SerializeField]private float roundTimer;
    private bool isRoundActive = false;
    public static int roundCount = 1;
    public TMP_Text textValue;
    public EnemyType enemyType;
    public PlayerStats playerStats;
    Enemy enemy;

    private void Start()
    {
        StartRound();
    }

    void Update()
    {
        if (isRoundActive)
        {
            roundTimer -= Time.deltaTime;
            if (roundTimer <= 0)
            {
                EndRound();
            }
        }
    }
    public static void ResetRoundCount()
    {
        roundCount = 1;
    }
    public void StartRound()
    {
        EnemyHealthCalculate.CalculateEnemyHealth(playerStats,enemyType);
        roundTimer = roundDuration;
        isRoundActive = true;
        ResetPlayerHealth();
        textValue.text = roundCount.ToString();

    }
    public void EndRound()
    {
        isRoundActive = false;
        ModifyEnemyStats();
        roundCount++;
        LoadCharacterScreen();
        
    }

    private void ResetPlayerHealth()
    {
        // Player'ýn canýný sýfýrla
        Player player = FindObjectOfType<Player>();
        if (player != null)
        {
            player.ResetHealth();
        }
    }

    private void ModifyEnemyStats()
    {
        // Hayatta kalan düþmanlarýn statlarýný deðiþtir
        Enemy[] enemies = FindObjectsOfType<Enemy>();
        foreach (var enemy in enemies)
        {

            EnemyModifyWeight.ModifyWeight(enemy);
            //Debug.Log("Fire = "+ enemyStats.fireWeight.Value +" Nature = "+ enemyStats.natureWeight.Value +" Water = "+enemyStats.waterWeight.Value); 

        }
    }

    private void LoadCharacterScreen()
    {
        // CharacterScreen isimli ekraný yükle
        SceneManager.LoadScene("CharacterScreen");
    }
}
