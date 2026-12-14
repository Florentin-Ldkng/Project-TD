using UnityEngine;

public class Ballista_Projectile : MonoBehaviour
{
    public Projectile projectile = new Projectile();
    public StatusEffects EffectsOnProjectiles;
    public ParticleSystem ParticleSystem;
    bool alreadyTriggered = false;

    private void OnEnable()
    {
        alreadyTriggered = false;
    }
    void FixedUpdate()
    {
        this.transform.Translate(Vector3.forward * projectile.speed);

        if (Mathf.Abs(this.transform.position.x) > 30 || Mathf.Abs(this.transform.position.z) > 30)
        {
            ProjectilePool.ReturnObjToPool(this.gameObject);
            alreadyTriggered = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!alreadyTriggered)
        {
            if (other.CompareTag("Placeable") || other.CompareTag("Path"))
            {
                ProjectilePool.ReturnObjToPool(this.gameObject);
                alreadyTriggered = true;
            }

            if (other.gameObject == projectile.target || projectile.target == null)
            {
                PlayParticle(other);
                other.gameObject.GetComponent<GenericEnemy>().RegisterProjectile(projectile);
                ProjectilePool.ReturnObjToPool(this.gameObject);
                alreadyTriggered = true;
            }     
            
        }
    }

    private void PlayParticle(Collider other)
    {
        var a = Instantiate(ParticleSystem, other.ClosestPointOnBounds(this.transform.position), ParticleSystem.transform.rotation);
        a.Play();
       
        Destroy(a.gameObject,1f);
    }
}
