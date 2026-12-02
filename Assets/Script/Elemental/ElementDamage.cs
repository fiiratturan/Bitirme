using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ElementDamage : MonoBehaviour,IAttackable
{
    public PlayerStats stats;
    public Animator animator;
    protected float resist;
    protected float elementalDamage;
    //protected IDamageable target;
    public delegate void AttackDelegate(IDamageable target);
    public AttackDelegate attackDelegate;
    protected Dictionary<IDamageable, Coroutine> evolveRoutine = new Dictionary<IDamageable, Coroutine>();
    protected virtual void Start()
    {
        animator = GetComponent<Animator>();
        attackDelegate += Attack;
    }

    public virtual void Attack(IDamageable target)
    {
        if (target != null)
        {
            if (target is Enemy enemy)
            {     
                target.TakeDamage(DamageCalculate());
            }
        }
    }
    public virtual float DamageCalculate()
    {
        float damage = ElementalDamageCalculate.CalculateDamageGiven(elementalDamage, resist);
        return damage;
    }
    public virtual void Evolve()
    {
        attackDelegate += EvolveAttack;
    }
    protected virtual void EvolveAttack(IDamageable target)
    {
    
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            IDamageable enemy = collision.GetComponent<IDamageable>();
            if (enemy != null)
            {
                attackDelegate?.Invoke(enemy);
            }

        }
    }
}
