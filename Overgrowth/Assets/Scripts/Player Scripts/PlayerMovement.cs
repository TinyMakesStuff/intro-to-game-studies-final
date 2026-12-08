using System.Collections.Generic;

using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    // Vars
    public bool canMove = true;
    public bool canAttack = true;
    public bool canBuild = true;
    public bool hasThorns = false;
    public int health = 100;
    public int maxHealth = 100;
    public int speed = 10;
    public int damage = 2;
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public Rigidbody rb;

    // Attacking specific vars
    public float attackCoolDown = 2f;
    public float coolDownTimer = 0;
    public int range = 10;
    public LayerMask enemyLayer;
    public LayerMask goodLayer;
    public GameObject bullet;

    // Hotbar and Building vars
    public int selected = 0;
    public List<GameObject> hotbarIcons;
    public List<UnityEngine.UI.Image> hotbarIconsImages;
    public List<UnityEngine.UI.Image> hotbarImages;
    public List<GameObject> placeables;
    public Camera mainCamera;
    public List<TextMeshProUGUI> inventoryText;
    public TextMeshProUGUI healthText;
    public List<Sprite> colorSprs;
    public PauseManager pauseManager;
    // Other UI
    public Slider healthBar;

    public Image damageVingette;
    public float damageVingetteDecrement;
    public List<TextMeshProUGUI> turretCostText;
    [SerializeField]
    public GameObject grassExplosion;
    // color stuff
    // public Color red = new Color(255, 119, 119);
    // public Color green = new Color(120, 255, 120);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i = 0; i < placeables.Count; i++)
        {
            if(placeables[i].GetComponent<PlaceableWrapper>().placeable.type == "turret")
            {
                for(int j = 0; j < 3; j++)
                {
                    placeables[i].GetComponent<PlaceableWrapper>().placeable.cost[j] = placeables[i].GetComponent<PlaceableWrapper>().placeable.originalCost[j];
                }
            }
        }

        for(int i = 0; i < 3; i++)
        {
            turretCostText[i].text = "- " + placeables[i].GetComponent<PlaceableWrapper>().placeable.cost[0] + " wood \n- " + placeables[i].GetComponent<PlaceableWrapper>().placeable.cost[1] + " petals \n- " + placeables[i].GetComponent<PlaceableWrapper>().placeable.cost[2] + " thorns";
        }

        GameData.Instance.startGame();
        // GameData.Instance.addPlant(0, placeables[2].GetComponent<PlaceableWrapper>().plantData);
        // GameData.Instance.addPlant(1, placeables[3].GetComponent<PlaceableWrapper>().plantData);
        RoundManager.Instance.startRound();
        updateInventory();
        updateColors();
    }

    void FixedUpdate()
    {
        if(canMove) {
            float hor = Input.GetAxis("Horizontal");
            float ver = Input.GetAxis("Vertical");

            if(hor == 0 && ver == 0)
            {
                animator.SetBool("IsWalking", false);
            } else
            {
                animator.SetBool("IsWalking", true);

                if(hor < 0)
                {
                    spriteRenderer.flipX = false;
                } else
                {
                    spriteRenderer.flipX = true;
                }
            }

            Vector3 move = new Vector3(hor, 0, ver);
            // transform.Translate(move * -speed * Time.deltaTime);
            // rb.MovePosition(move * -speed * Time.deltaTime);
            rb.linearVelocity = (move * -speed * Time.deltaTime);
        } else
        {
            rb.linearVelocity = new Vector3(0, 0, 0);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(canAttack)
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
        }

        if(canBuild)
        {
            moveHotbar();
            place();
        }

        if(!GameData.Instance.lost && health <= 0)
        {
            // SceneManager.LoadScene(0);
            pauseManager.loseGame();
            GameData.Instance.lost = true;
        }

        // healthText.text = "Health: " + health;
        healthBar.value = ((float)health)/50;

        //decrements damage vingette transparency 
        if (damageVingette.GetComponent<Image>().color.a > 0)
        {
            Color vingetteColor = damageVingette.GetComponent<Image>().color;
            vingetteColor.a -= damageVingetteDecrement;
            damageVingette.GetComponent<Image>().color = vingetteColor;
        }
    }

    // ATTACKING FUNCTIONS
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
        // Debug.Log(target);
        GameObject newBullet = Instantiate(bullet);
        newBullet.transform.position = transform.position;

        newBullet.GetComponent<BulletMove>().target = target;
        newBullet.GetComponent<BulletMove>().life = 1f;
        newBullet.GetComponent<BulletMove>().damage = damage;
    }

    // BUILDING FUNTIONS
    void moveHotbar()
    {
        if(Mouse.current.scroll.ReadValue().y > 0)
        {
            hotbarIconsImages[selected].color = new Color(hotbarIconsImages[selected].color.r, hotbarIconsImages[selected].color.g, hotbarIconsImages[selected].color.b, 0.5f);
            hotbarIcons[selected].transform.localScale = new Vector3(1, 1, 1);
            selected++;

            if(selected > 5)
            {
                selected = 0;
            }

            hotbarIcons[selected].transform.localScale = new Vector3(1.25f, 1.25f, 1.25f);
            hotbarIconsImages[selected].color = new Color(hotbarIconsImages[selected].color.r, hotbarIconsImages[selected].color.g, hotbarIconsImages[selected].color.b, 1);
        }

        if(Mouse.current.scroll.ReadValue().y < 0)
        {
            hotbarIconsImages[selected].color = new Color(hotbarIconsImages[selected].color.r, hotbarIconsImages[selected].color.g, hotbarIconsImages[selected].color.b, 0.5f);
            hotbarIcons[selected].transform.localScale = new Vector3(1, 1, 1);
            selected--;

            if(selected < 0)
            {
                selected = 5;
            }

            hotbarIcons[selected].transform.localScale = new Vector3(1.25f, 1.25f, 1.25f);
            hotbarIconsImages[selected].color = new Color(hotbarIconsImages[selected].color.r, hotbarIconsImages[selected].color.g, hotbarIconsImages[selected].color.b, 1);
        }
    }

    public void updateInventory()
    {
        // TODO: Fix this as UI changes

        // wood
        inventoryText[0].text = "" + GameData.Instance.resources[0];

        // petals
        inventoryText[1].text = "" + GameData.Instance.resources[1];

        // thorns
        inventoryText[2].text = "" + GameData.Instance.resources[2];

        inventoryText[3].text = "" + GameData.Instance.plantCount[0];
        inventoryText[4].text = "" + GameData.Instance.plantCount[1];
        inventoryText[5].text = "" + GameData.Instance.plantCount[2];

        inventoryText[6].text = "" + GameData.Instance.money;
    }

    void place()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, math.INFINITY, ~goodLayer))
            {
                GameObject clickedObject = hit.collider.gameObject;
                Debug.Log("HIT");
                
                if(clickedObject.tag == "clickable")
                {
                    Vector3 position = hit.point;
                    Placeable on = placeables[selected].GetComponent<PlaceableWrapper>().placeable;
                    
                    
                    if(on.type == "turret")
                    {
                        if(on.cost[0] <= GameData.Instance.resources[0] && on.cost[1] <= GameData.Instance.resources[1] && on.cost[2] <= GameData.Instance.resources[2])
                        {
                            for(int i = 0; i < 3; i++)
                            {
                                GameData.Instance.resources[i] -= on.cost[i];
                            }

                            GameObject newTurret = GameObject.Instantiate(placeables[selected]);
                            newTurret.transform.position = new Vector3(position.x, 1, position.z);

                            for(int i = 0; i < 3; i++)
                            {
                                on.cost[i]++;
                            }

                            turretCostText[selected].text = "- " + on.cost[0] + " wood \n- " + on.cost[1] + " petals \n- " + on.cost[2] + " thorns";

                            GameObject explosion = GameObject.Instantiate(grassExplosion);
                            explosion.transform.position = new Vector3(position.x, 1, position.z);
                        }
                    } else
                    {
                        if(GameData.Instance.plantCount[on.cost[0]] > 0)
                        {
                            PlantData pd = placeables[selected].GetComponent<PlaceableWrapper>().plantData;

                            // Remove personal buff, place plant
                            GameData.Instance.removePlant(pd.index, pd);
                            GameObject newPlant = GameObject.Instantiate(placeables[selected]);
                            newPlant.transform.position = new Vector3(position.x, 1, position.z);

                            GameObject explosion = GameObject.Instantiate(grassExplosion);
                            explosion.transform.position = new Vector3(position.x, 1, position.z);
                        }
                    }
                    //testing
                    //GameObject eexplosion = GameObject.Instantiate(grassExplosion);
                    //eexplosion.transform.position = new Vector3(position.x, 1, position.z);
                    //
                    updateInventory();
                    updateColors();
                }
            }
        }
    }

    public void OnTriggerEnter(UnityEngine.Collider col)
    {
        if(col.gameObject.tag == "Bullet" && col.gameObject.GetComponent<BulletMove>().attackPlayer)
        {
            health -= col.gameObject.GetComponent<BulletMove>().damage;

            Color vingetteColor = damageVingette.GetComponent<Image>().color;
            vingetteColor.a = 1f;
            damageVingette.GetComponent<Image>().color = vingetteColor;

            if (hasThorns && col.gameObject.GetComponent<BulletMove>().ogParent != null)
            {
                // this is disgusting, fix it later
                col.gameObject.GetComponent<BulletMove>().ogParent.GetComponent<BasicEnemyLogic>().health -=  col.gameObject.GetComponent<BulletMove>().damage;

                col.gameObject.GetComponent<BulletMove>().ogParent.GetComponent<BasicEnemyLogic>().checkForDeath();
            }

            Destroy(col.gameObject);

            if(!GameData.Instance.lost && health <= 0)
            {
                // SceneManager.LoadScene(0);
                GameData.Instance.lost = true;
                pauseManager.loseGame();
            }
        }
    }

    public void updateColors()
    {
        for(int i = 0; i < hotbarIcons.Count; i++)
        {
            PlaceableWrapper on = placeables[i].GetComponent<PlaceableWrapper>();

            if(on.placeable.type == "turret")
            {
                if(on.placeable.cost[0] <= GameData.Instance.resources[0] && on.placeable.cost[2] <= GameData.Instance.resources[2] && on.placeable.cost[1] <= GameData.Instance.resources[1])
                {
                    Debug.Log("had enough for turret");
                    // hotbarIcons[i].color = new Color(120f/255f, 255f/255f, 120f/255f, hotbarIcons[i].color.a);
                    hotbarIcons[i].GetComponent<Image>().sprite = colorSprs[1];
                } else
                {
                    Debug.Log("did not have enough for turret");
                    hotbarIcons[i].GetComponent<Image>().sprite = colorSprs[0];
                    // hotbarIcons[i].color = new Color(255f/255f, 119f/255f, 119f/255f, hotbarIcons[i].color.a);
                }
            } else
            {
                if(GameData.Instance.plantCount[on.placeable.cost[0]] > 0)
                {
                    Debug.Log("had enough for plant");
                    hotbarIcons[i].GetComponent<Image>().sprite = colorSprs[1];
                    // hotbarIcons[i].color = new Color(120f/255f, 255f/255f, 120f/255f, hotbarIcons[i].color.a);
                } else
                {
                    Debug.Log("did not have enough for [;ant]");
                    hotbarIcons[i].GetComponent<Image>().sprite = colorSprs[0];
                    // hotbarIcons[i].color = new Color(255f/255f, 119f/255f, 119f/255f, hotbarIcons[i].color.a);
                }
            }
        }
    }
}
