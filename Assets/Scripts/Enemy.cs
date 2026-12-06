using UnityEngine;

public class Enemy : MonoBehaviour
{
    public GameObject linearProjectile;
    public GameObject followingProjectile;
    public GameObject explosiveProjectile;

    public float speed;
    public float stoppingDistance;
    public float retreatDistance;
    public float attacksPerSecond;
    public int strongAttackCounter;

    private Transform player;
    private float attackSpeed;
    private float autoAttackTimer;
    private int attackCounter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        player = GameObject.FindGameObjectWithTag("Player").transform;

        attackSpeed = 1 / attacksPerSecond;
        autoAttackTimer = attackSpeed;
    }

    // Update is called once per frame
    void Update() {
        if (Vector2.Distance(transform.position, player.position) > stoppingDistance) {
            // Move enempy towards player position
            transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        } 
        else if (Vector2.Distance(transform.position, player.position) < stoppingDistance
            && Vector2.Distance(transform.position, player.position) > retreatDistance) {
            transform.position = this.transform.position;
        } 
        else if (Vector2.Distance(transform.position, player.position) < retreatDistance) {
            transform.position = Vector2.MoveTowards(transform.position, player.position, -speed * Time.deltaTime);
        }

        if(autoAttackTimer <= 0) {
            if(strongAttackCounter == -1) {
                Instantiate(explosiveProjectile, transform.position, Quaternion.identity);
            }
            else if (attackCounter < strongAttackCounter) {
                // Quaternion.identity = no rotation
                Instantiate(linearProjectile, transform.position, Quaternion.identity);
                attackCounter++;
                //Debug.Log("Linear projecile launched");
            }
            else {
                Instantiate(followingProjectile, transform.position, Quaternion.identity);
                attackCounter = 0;
                //Debug.Log("Following projecile launched");
            }
            
            autoAttackTimer = attackSpeed;
        } 
        else {
            autoAttackTimer -= Time.deltaTime;
        }
    }
}
