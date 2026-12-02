using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class FireDamage : ElementDamage
{

    //public GameObject fireEvolveAnimation;
    //private Dictionary<IDamageable,Coroutine> fireEvolveRoutine = new Dictionary<IDamageable, Coroutine>();

    private void OnEnable()
    {
        if (GameManager.Instance.fireEvolve)
        {
            attackDelegate += EvolveAttack;
        }
    }
    public override void Attack(IDamageable target)
    {
        elementalDamage = stats.fireDamage.Value;
        resist = ((Enemy)target).FireResist;
        base.Attack(target);
        //Debug.Log("water damage");
    }
    protected override void EvolveAttack(IDamageable target)
    {
        if (!evolveRoutine.ContainsKey(target))
        {
            evolveRoutine.Add(target, StartCoroutine(FireEvolve(target, 4f, 1f)));    
        }
    }
    public IEnumerator FireEvolve(IDamageable target, float duration, float interval)
    {
        if (target is Enemy enemy)
        {
            // Yakma animasyonunu etkinleþtir
            enemy.fireEvolveAnimation.SetActive(true);

            float elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                if (enemy == null)
                {
                    StopCoroutine(evolveRoutine[target]);
                    evolveRoutine.Remove(target);
                    yield break;
                }

                target.TakeDamage(DamageCalculate());
                yield return new WaitForSeconds(interval);
                elapsedTime += interval;
            }

            // Yakma animasyonunu devre dýþý býrak
            if (enemy == null)
            {
                StopCoroutine(evolveRoutine[target]);
                evolveRoutine.Remove(target);
                yield break;
            }
            else
            {
                enemy.fireEvolveAnimation.SetActive(false);
                StopCoroutine(evolveRoutine[target]);
                evolveRoutine.Remove(target);
            }
            
        }
    }
}
