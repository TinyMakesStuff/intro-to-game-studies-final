using System.Collections.Generic;
using UnityEngine;

public class AttackPlantLogic : MonoBehaviour
{
    public List<GameObject> currentCollisions;
    public int effect;
    public PlaceableWrapper pw;
    public LayerMask bulletLayer;
    public float bulletRadius;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pw = gameObject.GetComponent<PlaceableWrapper>();
        effect = pw.plantData.effectAmount;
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
                    // Destroy(gameObject);
                    revert();
                }
            }
        }
    }

    public void newValue(int toAdd)
    {
        for(int i = 0; i < currentCollisions.Count; i++)
        {
            if(currentCollisions[i] != null)
            {
                if(currentCollisions[i].tag == "player")
                {
                    currentCollisions[i].GetComponent<PlayerMovement>().damage += toAdd;
                } else if(currentCollisions[i].tag == "gunTurret")
                {
                    currentCollisions[i].GetComponent<GunTurretLogic>().damage += toAdd;
                }
            }
        }
    }

    void OnCollisionEnter(Collision col)
    {
        Debug.Log("collision entered " + col.gameObject.tag);

        if(col.gameObject.tag == "player")
        {
            Debug.Log("ADDING TO PLAYER");
            col.gameObject.GetComponent<PlayerMovement>().damage += effect;
            Debug.Log(col.gameObject.GetComponent<PlayerMovement>().damage);
            currentCollisions.Add(col.gameObject);
        } else if(col.gameObject.tag == "gunTurret")
        {
            col.gameObject.GetComponent<GunTurretLogic>().damage += effect;
            currentCollisions.Add(col.gameObject);
        } 
    }

    void OnCollisionExit(Collision col)
    {
        if(col.gameObject.tag == "player")
        {
            Debug.Log("exited");
            col.gameObject.GetComponent<PlayerMovement>().damage -= effect;
            currentCollisions.Remove(col.gameObject);
        } else if(col.gameObject.tag == "gunTurret")
        {
            currentCollisions.Remove(col.gameObject);
        }
    }

    public void revert()
    {
        for(int i = 0; i < currentCollisions.Count; i++)
        {
            if(currentCollisions[i] != null)
            {
                if(currentCollisions[i].gameObject.tag == "player")
                {
                    currentCollisions[i].gameObject.GetComponent<PlayerMovement>().damage -= effect;
                } else
                {
                    currentCollisions[i].gameObject.GetComponent<GunTurretLogic>().damage -= effect;
                }
            }
        }

        Destroy(gameObject);
    }
}
