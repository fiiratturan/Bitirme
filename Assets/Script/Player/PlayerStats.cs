using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/PlayerStats", order = 1)]
public class PlayerStats : ScriptableObject
{
    public MainStat health = new(6);
    public MainStat speed = new(6);
    public MainStat currentLevel = new(1);
    public MainStat statPoint = new(0);
    public ElementalStat fireDamage = new(1);
    public ElementalStat natureDamage = new(1);
    public ElementalStat waterDamage = new(1);
    public int xpToNextLevel = 200;
    public int currentXP = 0;

    private MainStat _defaultSpeed = new(6);
    private MainStat _defaultLevel = new(1);
    private MainStat _statPoint = new(0);
    private ElementalStat _defaultFireDamage = new(1);
    private ElementalStat _defaultNatureDamage = new(1);
    private ElementalStat _defaultWaterDamage = new(1);
    private int _XP = 0;


    public void ResetValues()
    {
        // Default deðerleri geri yükle
        speed = _defaultSpeed;
        currentLevel = _defaultLevel;
        statPoint = _statPoint;
        fireDamage = _defaultFireDamage;
        natureDamage = _defaultNatureDamage;
        waterDamage = _defaultWaterDamage;
        currentXP = _XP;
    }
}

