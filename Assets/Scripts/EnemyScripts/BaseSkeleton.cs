using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class BaseSkeleton : MonoBehaviour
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
        gEnemy.CalculateDamage(projectile.damage);
    }
}
