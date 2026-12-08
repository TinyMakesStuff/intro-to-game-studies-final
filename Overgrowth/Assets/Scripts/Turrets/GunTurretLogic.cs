using UnityEngine;

public class GunTurretLogic : MonoBehaviour
{
    // VARIABLES
    public int range;
    public LayerMask enemyLayer;
    public GameObject bullet;
    public float attackCoolDown = 2f;
    public float coolDownTimer = 0;
    public float bulletRadius;
    public LayerMask bulletLayer;
    public int damage;
    public PlaceableWrapper pw;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pw = gameObject.GetComponent<PlaceableWrapper>();
    }

    // Update is called once per frame
    void Update()
    {
        coolDownTimer -= Time.deltaTime;
        if(coolDownTimer <= 0f)
        {
            Transform target = getClosestEnemy();
            if(target != null)
            {
                attack(target);
                coolDownTimer = attackCoolDown;
            }
        }

        Collider[] hitColliders = Physics.OverlapSphere(transform.position, bulletRadius, bulletLayer);
        foreach(Collider col in hitColliders)
        {
            BulletMove bm = col.gameObject.GetComponent<BulletMove>();

            if(bm.attackPlayer)
            {
                pw.health -= bm.damage;

                if(pw.hasThorns && bm.ogParent != null)
                {
                    bm.ogParent.GetComponent<BasicEnemyLogic>().health -= bm.damage;

                    bm.ogParent.GetComponent<BasicEnemyLogic>().checkForDeath();
                }

                Destroy(bm.gameObject);

                if(pw.health <= 0)
                {
                    Destroy(gameObject);
                }
            }
        }
    }

    Transform getClosestEnemy()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, range, enemyLayer);

        Transform closestEnemy = null;
        float closestDistanceSqr = Mathf.Infinity;

        foreach(Collider col in hitColliders)
        {
            Vector3 directionToTarget = col.transform.position - transform.position;
            float dSqrToTarget = directionToTarget.sqrMagnitude;

            if(dSqrToTarget < closestDistanceSqr)
            {
                closestDistanceSqr = dSqrToTarget;
                closestEnemy = col.transform;
            }
        }

        return closestEnemy;
    }

    void attack(Transform target)
    {
        // then, spawn a projectile
        // Debug.Log(target);
        GameObject newBullet = Instantiate(bullet);
        newBullet.transform.position = transform.position;

        newBullet.GetComponent<BulletMove>().target = target;
        newBullet.GetComponent<BulletMove>().life = 0.5f;
        newBullet.GetComponent<BulletMove>().damage = damage;
    }
}
