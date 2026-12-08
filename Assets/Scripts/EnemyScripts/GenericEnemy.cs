using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenericEnemy : MonoBehaviour
{
    public List<GameObject> Path;
    public Enemy EnemyStats;
    public Animator animator;
    public int index = 0;
    private Projectile lastHit;
    public AnimationClip walkClip;
    public CapsuleCollider cCollider;
    public EnemyController eController;

    private int Hp;
    private int Armor;
    private float Speed;
    private int XPGiven;
    private bool stealth;

    private bool dead = false;


    public void Init(List<GameObject> Path, EnemyController eController)
    {
        this.Path = Path;
        this.eController = eController;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Hp = EnemyStats.Hp;
        Armor = EnemyStats.Armor;
        Speed = EnemyStats.Speed;
        XPGiven = EnemyStats.XPGiven;
        stealth = EnemyStats.stealth;


        ChangeSpeed();
    }

    private void FixedUpdate()
    {
        this.transform.LookAt(Path[index].transform.position + (Vector3.up * .5f));        

        if (animator.GetCurrentAnimatorStateInfo(0).IsName(walkClip.name))
        {
            this.transform.Translate((Vector3.forward * Speed) * Time.deltaTime);
        }

        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("WalkNode"))
        {
            if (index < Path.Count - 1)
            {
                index++;
            }
            else
            {
                dead = true;
                cCollider.enabled = false;
                eController.RemoveEnemy(this.gameObject,DeathType.EndOfMap, EnemyStats);
                Destroy(this.gameObject);
            }
        }
    }

    public void RegisterProjectile(Projectile projectile)
    {
        if (!dead)
        {
            lastHit = projectile;
            Hp -= projectile.damage;

            if (Hp <= 0)
                Death();
        }
        
            
    }

    private void Death()
    {
        dead = true;

        cCollider.enabled = false;
        animator.SetBool("Dead", true);

        eController.RemoveEnemy(this.gameObject,DeathType.Tower,EnemyStats);

        if (lastHit != null)
            lastHit.originTower.SendMessage("EarnXP", XPGiven);


        Destroy(this.gameObject, 1);
    }

    private void ChangeSpeed()
    {
        animator.SetFloat("MovementSpeed", Speed);
    }
}
