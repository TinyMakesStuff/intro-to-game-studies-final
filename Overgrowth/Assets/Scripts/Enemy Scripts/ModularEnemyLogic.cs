using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.UIElements;

public class ModularEnemyLogic : MonoBehaviour
{
    // Variables

    // Player variables
    public PlayerMovement pm;
    public GameObject player;
    public GameObject seasonManager = null;
    // Enemy specific variables
    public Transform currentTarget;
    private int health;
    private int damage;
    public float speed;
    private float maxSpeed;
    private int attackRange;
    private bool canMove = true;
    private bool canAttack;
    private bool shoots;
    public bool initialFlip; // not presetable
    private float attackTimer;
    private float attackCooldown;
    private float composterValue;

    private List<int> resources;
    private int money;

    private int range;
    public LayerMask goodLayer; // not preset-able
    public SpriteRenderer spriteRenderer; // not preset-able
    private GameObject bullet; 
    
    private int lastSeason = -1; // Records last season: -1 indicates that the program has not done setup for the season
    public List<Dictionary<string, object>> seasonPresets;
    
    public List<Dictionary<string, int>> testDict =new List<Dictionary<string, int>>{ new Dictionary<string, int> { { "My number", 0 } } , new Dictionary<string, int> { { "My number but + 1", 0 } } };
    public List<int> testInt = new List<int> {1, 2, 3,4};
    string[] presetableVariables = { 
        "bullet", 
        "range", 
        "money", 
        "resources", 
        "composterValue", 
        "attackCooldown", 
        "attackTimer", 
        "shoots", 
        "canAttack", 
        "canMove" , 
        "attackRange" , 
        "maxSpeed" , 
        "speed", 
        "damage" , 
        "health" };
    public int seasonAmount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("PlayerSprite");
        seasonManager = GameObject.Find("SeasonManager");
        if (seasonManager.GetComponent<SeasonManager>().seasonAmount != seasonAmount)
        {
            throw new Exception("ModularEnemyLogic has mismatched seasonAmount compared with SeasonManager");
        }
        currentTarget = player.transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (canMove)
        {
            attackTimer -= Time.deltaTime;

            Transform newTarget = getNewTarget();
            if (newTarget == null)
            {
                currentTarget = player.transform;
            }
            else
            {
                currentTarget = newTarget;
            }

            float curDistance = Vector3.Distance(transform.position, currentTarget.position);

            if (curDistance > attackRange)
            {
                float py = transform.position.y;
                transform.position = Vector3.MoveTowards(transform.position, currentTarget.position, speed * Time.deltaTime);
                transform.position = new Vector3(transform.position.x, py, transform.position.z);
            }
            else
            {
                if (attackTimer <= 0)
                {
                    if (!shoots)
                    {
                        attack();
                    }
                    else
                    {
                        shoot();
                    }

                    attackTimer = attackCooldown;
                }
            }

            if (player.transform.position.x > transform.position.x)
            {
                spriteRenderer.flipX = !initialFlip;
            }
            else
            {
                spriteRenderer.flipX = initialFlip;
            }
        }
    }
    private void OnValidate()
    {
        testDict.ElementAt(0)["My number"] = seasonAmount;
        testDict.ElementAt(0)["My number but + 1"] = seasonAmount + 1;
        if (seasonPresets.Count > seasonAmount)
        {
            while (seasonPresets.Count > seasonAmount && seasonPresets.Count > 0)
            {
                seasonPresets.RemoveAt(seasonPresets.Count - 1);
            }
        } else if (seasonPresets.Count < seasonAmount)
        {
            while (seasonPresets.Count < seasonAmount && seasonPresets.Count > 0)
            {
                seasonPresets.Add(InstantiateSeasonDictionary());
            }
        }

    }
    void attack()
    {
        if (currentTarget.tag == "player")
        {
            player.GetComponent<PlayerMovement>().health -= damage;

            if (player.GetComponent<PlayerMovement>().hasThorns)
            {
                health -= damage;

                checkForDeath();
            }
        }
        else
        {
            currentTarget.gameObject.GetComponent<PlaceableWrapper>().health -= damage;

            if (currentTarget.GetComponent<PlaceableWrapper>().hasThorns)
            {
                health -= damage;
            }

            if (currentTarget.gameObject.GetComponent<PlaceableWrapper>().health <= 0)
            {
                if (currentTarget.tag != "composter")
                {
                    Destroy(currentTarget.gameObject);
                }
                else
                {
                    currentTarget.GetComponent<ComposterLogic>().revert();
                }
            }

            checkForDeath();
        }
    }

    void shoot()
    {
        Debug.Log("Shoot");
        GameObject newBullet = Instantiate(bullet);
        newBullet.transform.position = transform.position;

        newBullet.GetComponent<BulletMove>().target = currentTarget;
        newBullet.GetComponent<BulletMove>().life = 1f;
        newBullet.GetComponent<BulletMove>().damage = damage;
        newBullet.GetComponent<BulletMove>().ogParent = gameObject;
    }

    Transform getNewTarget()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, range, goodLayer);

        Transform closestEnemy = null;
        float closestDistanceSqr = Mathf.Infinity;

        foreach (Collider col in hitColliders)
        {
            Vector3 directionToTarget = col.transform.position - transform.position;
            float dSqrToTarget = directionToTarget.sqrMagnitude;

            if (dSqrToTarget < closestDistanceSqr)
            {
                closestDistanceSqr = dSqrToTarget;
                closestEnemy = col.transform;
            }
        }

        return closestEnemy;
    }

    void checkForComposters()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, range, goodLayer);

        foreach (Collider col in hitColliders)
        {
            if (col.gameObject.tag == "composter")
            {
                col.gameObject.GetComponent<ComposterLogic>().updateEffect(composterValue);
            }
        }
    }

    public void OnTriggerEnter(UnityEngine.Collider col)
    {
        if (col.gameObject.tag == "Bullet" && !col.gameObject.GetComponent<BulletMove>().attackPlayer)
        {
            health -= col.gameObject.GetComponent<BulletMove>().damage;
            Destroy(col.gameObject);

            checkForDeath();
        }
    }

    public void checkForDeath()
    {
        if (health <= 0)
        {
            for (int i = 0; i < 3; i++)
            {
                GameData.Instance.resources[i] += resources[i];
            }

            GameData.Instance.money += money;
            player.GetComponent<PlayerMovement>().updateInventory();
            player.GetComponent<PlayerMovement>().updateColors();
            checkForComposters();
            Destroy(gameObject);
        }
    }
    private Dictionary<string, object> InstantiateSeasonDictionary()
    {
        Dictionary<string, object> returnDict = new Dictionary<string, object>();
        foreach (string x in presetableVariables){
            returnDict.Add(x, this.GetType().GetField(x, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic).GetValue(this));
        }
        return returnDict;
    }
    private void implementSeasonDictionary(Dictionary<string, object> dict)
    {
        foreach (string x in dict.Keys)
        {
            this.GetType().GetField(x, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic).SetValue(this, dict[x]);
        }
    }
    //https://stackoverflow.com/questions/9801624/get-name-of-a-variable-or-parameter
    //member name retriever is taken from a slack overflow post by olidev March 21 2012
    public static string GetMemberName<T>(Expression<Func<T>> memberExpression)
    {
        MemberExpression expressionBody = (MemberExpression)memberExpression.Body;
        return expressionBody.Member.Name;
    }
}
