using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class FrostBloomLogic : MonoBehaviour
{
    public List<BasicEnemyLogic> currentEnemies;
    public LayerMask enemyLayer;
    public float range;
    public float bulletRadius;
    public LayerMask bulletLayer;
    public PlaceableWrapper pw;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pw = gameObject.GetComponent<PlaceableWrapper>();
    }

    // Update is called once per frame
    void Update()
    {
        // Enemy checks
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, range, enemyLayer);
        List<BasicEnemyLogic> bel = new List<BasicEnemyLogic>();

        for(int i = 0; i < hitColliders.Length; i++)
        {
            Collider col = hitColliders[i];
            BasicEnemyLogic on = col.GetComponent<BasicEnemyLogic>();

            if(!currentEnemies.Contains(on))
            {
                bel.Add(on);
                currentEnemies.Add(on);
                on.speed = on.maxSpeed/2;
            }
        }

        for(int i = 0; i < currentEnemies.Count; i++)
        {
            BasicEnemyLogic on = currentEnemies[i];

            if(on != null)
            {
                if(!bel.Contains(on))
                {
                    on.speed = on.maxSpeed;
                    currentEnemies.Remove(on);
                }
            }
        }

        // bullet checks
        hitColliders = Physics.OverlapSphere(transform.position, bulletRadius, bulletLayer);
        foreach(Collider col in hitColliders)
        {
            BulletMove bm = col.gameObject.GetComponent<BulletMove>();

            if(bm.attackPlayer)
            {
                pw.health -= bm.damage;

                if(pw.hasThorns && bm.ogParent)
                {
                    bm.ogParent.GetComponent<BasicEnemyLogic>().health -= bm.damage;

                    bm.ogParent.GetComponent<BasicEnemyLogic>().checkForDeath();
                }

                Destroy(bm.gameObject);

                if(pw.health <= 0)
                {
                    // Destroy(gameObject);
                    revert();
                }
            }
        }
    }

    public void revert()
    {
        for(int i = 0; i < currentEnemies.Count; i++)
        {
            BasicEnemyLogic on = currentEnemies[i];

            if(on != null)
            {
                on.speed = on.maxSpeed;
            }
        }

        Destroy(gameObject);
    }
}
