using System.Collections.Generic;
using UnityEngine;

public class CactusLogic : MonoBehaviour
{
    public PlaceableWrapper pw;
    public LayerMask bulletLayer;
    public float bulletRadius;
    public List<GameObject> currentCollisions = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pw = gameObject.GetComponent<PlaceableWrapper>();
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

    void OnCollisionEnter(Collision col)
    {
        Debug.Log("collision entered " + col.gameObject.tag);

        if(col.gameObject.tag == "player")
        {
            col.gameObject.GetComponent<PlayerMovement>().hasThorns = true;
            currentCollisions.Add(col.gameObject);
        } else if(col.gameObject.tag == "gunTurret" || col.gameObject.tag == "attackPlant" || col.gameObject.tag == "composter" || col.gameObject.tag == "frostBloom")
        {
           col.gameObject.GetComponent<PlaceableWrapper>().hasThorns = true;
           col.gameObject.GetComponent<PlaceableWrapper>().cactusCount++;
           currentCollisions.Add(col.gameObject);
        } 
    }

    void OnCollisionExit(Collision col)
    {
        if(col.gameObject.tag == "player")
        {
            col.gameObject.GetComponent<PlayerMovement>().hasThorns = false;
            currentCollisions.Remove(col.gameObject);
        } else if(col.gameObject.tag == "gunTurret" || col.gameObject.tag == "attackPlant" || col.gameObject.tag == "composter")
        {
            col.gameObject.GetComponent<PlaceableWrapper>().hasThorns = false;
            currentCollisions.Remove(col.gameObject);
        }
    }

    public void revert()
    {
        for(int i = 0; i < currentCollisions.Count; i++)
        {
            GameObject on = currentCollisions[i];

            if(on != null)
            {
                if(on.tag == "player")
                {
                    on.GetComponent<PlayerMovement>().hasThorns = false;
                } else
                {
                    PlaceableWrapper pw = on.GetComponent<PlaceableWrapper>();
                    pw.cactusCount--;

                    if(pw.cactusCount <= 0)
                    {
                        pw.cactusCount = 0;
                        pw.hasThorns = false;
                    }
                }
            }
        }

        Destroy(gameObject);
    }
}
