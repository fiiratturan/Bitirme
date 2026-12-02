using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public GameObject enemyPrefab;
    public EnemyType enemyType;
    //private int numberOfEnemies = 10;
    private float startDelay = 1f; // Ýlk çaðrýlma gecikmesi
    //private float repeatRate = 8f; // Tekrarlama aralýðý
    // Start is called before the first frame update

    void Start()
    {
        InvokeRepeating(nameof(Spawn), startDelay, enemyType.repeatRate);
    }
    void Spawn()
    {
        EnemyNumberAndRepeat();
        for (int i=0; i < enemyType.numberOfEnemies; i++)
        { 
            Instantiate(enemyPrefab, GetRandomPosition(), Quaternion.identity);
        }       
    }
    private void EnemyNumberAndRepeat()
    {
        if(RoundManager.roundCount%2==0)
        {
            if(enemyType.numberOfEnemies <= 25)
            {
                enemyType.numberOfEnemies++;
                Debug.Log("enemy arttý");
            }
            if(enemyType.repeatRate >= 2f)
            {
                enemyType.repeatRate -= 0.5f;
                Debug.Log("süre kýsaldý");
            }
            
        }
    }

    Vector2 GetRandomPosition()
    {
        //Düþmanlarýn spawn alanýný düzenleyerek, doðru bir þekilde spawnlanmasýný saðlayýn.
        Vector2 randomPosition = (Vector2)transform.position + new Vector2(Random.Range(-13f, 15f), Random.Range(-10f, 10f));
        return randomPosition;
    }
}
