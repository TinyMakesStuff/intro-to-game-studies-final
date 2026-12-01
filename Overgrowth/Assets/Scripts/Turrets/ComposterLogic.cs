using System.Collections.Generic;
using UnityEngine;

public class ComposterLogic : MonoBehaviour
{
    public List<GameObject> plants;
    public List<BasicEnemyLogic> enemies;
    public LayerMask goodLayer;
    public PlaceableWrapper pw;
    public int range;
    public int oldValue;
    public int effectValue;
    public float nextValue;
    public float bulletRadius;
    public LayerMask bulletLayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pw = gameObject.GetComponent<PlaceableWrapper>();
        updateEffect(1);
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
                    revert();
                }
            }
        }
    }

    public void updateEffect(float amount)
    {
        nextValue += amount;
        oldValue = effectValue;
        int toAdd = 0;

        while(nextValue >= 1)
        {
            nextValue -= 1;
            effectValue++;
            toAdd++;
        }

        if(oldValue != effectValue)
        {
            foreach(GameObject cur in plants)
            {
                if(cur != null && cur.gameObject.tag == "attackPlant")
                {
                    cur.gameObject.GetComponent<AttackPlantLogic>().effect += toAdd;
                    cur.gameObject.GetComponent<AttackPlantLogic>().newValue(toAdd);
                }
            }
        }
    }

    public void revert()
    {
        foreach(GameObject cur in plants)
        {
            if(cur != null && cur.gameObject.tag == "attackPlant")
            {
                cur.gameObject.GetComponent<AttackPlantLogic>().effect -= effectValue;
                cur.gameObject.GetComponent<AttackPlantLogic>().newValue(-effectValue);
            }

        }

        Destroy(gameObject);
    }

    void OnCollisionEnter(Collision col)
    {
        if(col.gameObject.tag == "attackPlant")
        {
            col.gameObject.GetComponent<AttackPlantLogic>().effect += effectValue;
            col.gameObject.GetComponent<AttackPlantLogic>().newValue(effectValue);
            plants.Add(col.gameObject);
        }
    }

    void OnCollisionExit(Collision col)
    {
        if(col.gameObject.tag == "attackPlant")
        {
            plants.Remove(col.gameObject);
        }
    }
}
