using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomEnemyModifier : MonoBehaviour
{

    private Enemy _enemy;
    [SerializeField] private float _statsCount = 0;

    private float _fireWeight = 1f;
    private float _natureWeight = 1f;
    private float _waterWeight = 1f;
    private float _totalWeight = 0f;

    private void Start()
    {
        _enemy = GetComponent<Enemy>();

        _fireWeight = EnemyModifyWeight.fireWeight;
        _natureWeight = EnemyModifyWeight.natureWeight;
        _waterWeight = EnemyModifyWeight.waterWeight;

        _statsCount = _enemy.playerStats.fireDamage.Value + _enemy.playerStats.natureDamage.Value + _enemy.playerStats.waterDamage.Value;

        _totalWeight = _fireWeight + _natureWeight + _waterWeight;

        GetWeightedRandomElement();
    }
    private void GetWeightedRandomElement()
    {
        // Rastgele bir deðer üretin
        float randomValue = Random.Range(0, _totalWeight);

        // Aðýrlýklar arasýnda rastgele deðeri bulun
        if (randomValue < _fireWeight)
        {
            _enemy.FireResist += _statsCount;
            _enemy.animator.SetBool("red", true);
            
        }
        else if (randomValue < _fireWeight + _natureWeight)
        {
            _enemy.NatureResist += _statsCount;
            _enemy.animator.SetBool("green", true);
            
        }
        else if (randomValue < _fireWeight + _natureWeight + _waterWeight)
        {
            _enemy.WaterResist += _statsCount;
            _enemy.animator.SetBool("blue", true);
            
        }
    }

}
