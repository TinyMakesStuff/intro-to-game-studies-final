using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class FrostBloomLogic : MonoBehaviour
{
    public List<BasicEnemyLogic> currentEnemies;
    public LayerMask enemyLayer;
    public float range;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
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
    }
}
