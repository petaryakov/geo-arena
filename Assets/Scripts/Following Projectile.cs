using UnityEngine;

public class FollowingProjectile : Projectile
{
    //[SerializeField] private float speed;
    [SerializeField] private float lifeTime;
    //[SerializeField] private int damage;

    private float creationTime;
    private Transform player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        player = GameObject.FindGameObjectWithTag("Player").transform;

        creationTime = Time.time;
    }

    // Update is called once per frame
    void Update() {
        // to make the projectile move towards the player => Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        transform.up = player.position - transform.position;
        transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);

        //make it to be destoroyed after some time (NOT DISTANCE)
        if ( Time.time - creationTime >= lifeTime) {
            DestroyProjectile();
        }
    }

    //void OnTriggerEnter2D(Collider2D other) {
    //    //Debug.Log("Collided Tag/Name: " + other.gameObject.tag + "/" + other.gameObject.name);
    //    if (!other.CompareTag("Enemy") && !other.CompareTag("Untagged")) {
    //        Debug.Log("Destroyed after hitting Tag/Name: " + other.gameObject.tag + "/" + other.gameObject.name);
    //        DestroyProjectile();
    //    }
    //}

    //void DestroyProjectile() {
    //    Destroy(gameObject);
    //}
}
