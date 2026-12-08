using System;
using UnityEngine;

public class KnightSkeleton : MonoBehaviour
{
    public GenericEnemy gEnemy;


    public void Start()
    {
        gEnemy.ProjectileHit += DamageCalc;
    }

    public void OnDestroy()
    {
        gEnemy.ProjectileHit -= DamageCalc;
    }
    public void DamageCalc(Projectile projectile)
    {
        if (gEnemy.statusEffects.Contains(StatusEffects.Exposed))
        {
            gEnemy.CalculateDamage(projectile.damage);
        }
        else
        {

            int reduced = Mathf.Max(0,Mathf.RoundToInt(projectile.damage - Math.Max(1, projectile.damage * (gEnemy.EnemyStats.Armor / 100f))));
            Debug.Log(reduced);
            gEnemy.CalculateDamage(reduced);


        }
    }
}
