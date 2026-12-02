using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class EnemyModifyWeight
{
    public static float fireWeight = 1f;
    public static float natureWeight = 1f;
    public static float waterWeight = 1f;

    public static void ModifyWeight(Enemy enemy)
    {
        
        if (GetMaxResist(enemy) == enemy.FireResist)
        {
            fireWeight += 0.01f;
        }
        else if (GetMaxResist(enemy) == enemy.NatureResist)
        {
            natureWeight += 0.01f;
        }
        else if (GetMaxResist(enemy) == enemy.WaterResist)
        {
            waterWeight += 0.01f;
        }
        else if(enemy==null)
        {
            Debug.Log("Enemy not found");
        }
    }

    private static float GetMaxResist(Enemy enemy)
    {
        return Mathf.Max(enemy.FireResist, enemy.NatureResist, enemy.WaterResist);
    }
}
