using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/EnemyType", order = 2)]
public class EnemyType : ScriptableObject
{
    public float health = 1f;
    public float repeatRate = 8f;
    public int numberOfEnemies = 10;

    private float _defaultHealth = 1f;
    private float _moveSpeed = 3f;
    private float _repeatRate = 8f;
    private int _numberOfEnemies = 10;
    //private float _slowSpeed = 0.5f;

    public float MoveSpeed => _moveSpeed;
    //public float SlowSpeed => _slowSpeed;

    public void ResetValues()
    {
        // Default deðerleri geri yükle
        health = _defaultHealth;
        repeatRate= _repeatRate;
        _numberOfEnemies = numberOfEnemies;
    }
}
