using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerLevel : MonoBehaviour
{
    public Slider slider;
    public TMP_Text levelCount;
    public GameObject skillUpgradePanel;
    public PlayerStats playerStats;
    public Player player;

    private void Start()
    {
        skillUpgradePanel.SetActive(false);
        UpdateUI();
        //skillUpgradePanel.SetActive(false);
    }
    public void GainXP(int amount)
    {
        playerStats.currentXP += amount;
        if (playerStats.currentXP >= playerStats.xpToNextLevel)
        {
            LevelUp();
        }
        UpdateUI();
    }
    private void LevelUp()
    {
        player.ResetHealth();
        playerStats.currentLevel.Value++;
        playerStats.currentXP = 0;
        playerStats.statPoint.Value++;
        playerStats.xpToNextLevel += 20;
        Time.timeScale = 0f;
        skillUpgradePanel.SetActive(true);
    }
    private void UpdateUI()
    {
        float sliderUpdateValue = ((100f * playerStats.currentXP) / playerStats.xpToNextLevel) /100f;
        slider.value = sliderUpdateValue;
        levelCount.text = playerStats.currentLevel.Value.ToString();
    }



 }
