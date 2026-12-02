using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterDamage : ElementDamage
{
    
    //private Coroutine waterEvolveCoroutine;
    private void OnEnable()
    {
        if (GameManager.Instance.waterEvolve)
        {
            attackDelegate += EvolveAttack;
        }
    }
    public override void Attack(IDamageable target)
    {
        elementalDamage = stats.waterDamage.Value;
        resist = ((Enemy)target).WaterResist;
        base.Attack(target);
        //Debug.Log("water damage");
    }
    protected override void EvolveAttack(IDamageable target)
    {
        if (!evolveRoutine.ContainsKey(target))
        {
            evolveRoutine.Add(target, StartCoroutine(WaterEvolve(target, 2f, 0.3f)));
        }
    }
    public IEnumerator WaterEvolve(IDamageable target, float duration, float slowSpeed)
    {
        if (target is Enemy enemy)
        {
            EnemyMovement enemyMovement = enemy.GetComponent<EnemyMovement>();
            Rigidbody2D rigidbody2D = enemy.GetComponent<Rigidbody2D>();

            // Water evolve animasyonunu etkinleþtir
            enemy.waterEvolveAnimation.SetActive(true);

            enemyMovement.currentMoveSpeed = slowSpeed;
            rigidbody2D.mass = 20f;
            yield return new WaitForSeconds(duration);

            if (enemy == null)
            {
                StopCoroutine(evolveRoutine[target]);
                evolveRoutine.Remove(target);
                yield break;
            }

            enemyMovement.currentMoveSpeed = enemyMovement.enemyType.MoveSpeed;
            rigidbody2D.mass = 1f;
            enemy.waterEvolveAnimation.SetActive(false);
            StopCoroutine(evolveRoutine[target]);
            evolveRoutine.Remove(target);

        }
    }
}
