using UnityEngine;

public class LinearProjectile : Projectile
{
    //[SerializeField] private float speed;
    //[SerializeField] private int damage;

    private Transform player;
    private Vector2 target;
    private Vector2 startingPoint;
    private Vector2 direction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        player = GameObject.FindGameObjectWithTag("Player").transform;

        startingPoint = transform.position;

        target = new Vector2(player.position.x, player.position.y);
        direction = (target - startingPoint).normalized;
    }

    // Update is called once per frame
    void Update() {
        // to make the projectile move towards the player => Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        //transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);

        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        if (Vector2.Distance(startingPoint, transform.position) > 8) {
            DestroyProjectile();
        }
        //if (transform.position.x == target.x && transform.position.y == target.y) {
        //    DestoryProjectile();
        //}
    }

    //void OnTriggerEnter2D(Collider2D other) {
    //    //Debug.Log("Collided Tag: " + other.gameObject.tag);
    //    if (!other.CompareTag("Enemy") && !other.CompareTag("Untagged")) {
    //        DestroyProjectile();
    //    }
    //}

    //void DestroyProjectile() {
    //    Destroy(gameObject);
    //}
}
