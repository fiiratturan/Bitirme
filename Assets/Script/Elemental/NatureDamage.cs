using System.Collections;

using UnityEngine;

public class NatureDamage : ElementDamage
{
    public Player player;
    private bool isHealing = false;

    private void Update()
    {
        if (GameManager.Instance.natureEvolve && !isHealing)
        {
            StartCoroutine(NatureEvolve());
        }
    }
    public override void Attack(IDamageable target)
    {
        elementalDamage = stats.natureDamage.Value;
        resist = ((Enemy)target).NatureResist;
        base.Attack(target);
    }
    protected override void EvolveAttack(IDamageable target)
    {
        
    }

    public IEnumerator NatureEvolve()
    {
        isHealing = true;

        while (true)
        {
            if (player.CurrentHealth < 6)
            {
                player.CurrentHealth += 1;
                if (player.CurrentHealth > 6)
                {
                    player.CurrentHealth = 6;
                }

                StartCoroutine(RestoreHealth.restoreHealth(player));
            }

            yield return new WaitForSeconds(5f);
        }

    }
}
