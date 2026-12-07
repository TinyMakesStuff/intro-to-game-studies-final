using UnityEngine;

public class FenceLogic : MonoBehaviour
{
    public float bulletRadius;
    public LayerMask bulletLayer;
    public PlaceableWrapper pw;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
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
}
