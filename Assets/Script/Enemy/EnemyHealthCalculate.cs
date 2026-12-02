using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class EnemyHealthCalculate
{
    public static void CalculateEnemyHealth(PlayerStats playerStats, EnemyType enemyType)
    {
        float statsCount = playerStats.fireDamage.Value + playerStats.natureDamage.Value + playerStats.waterDamage.Value;
        enemyType.health = enemyType.health + (statsCount / (1 + (1 * enemyType.health)));
    }
}
