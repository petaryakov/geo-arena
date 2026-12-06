using System;
using Unity.VisualScripting;
using UnityEngine;

public class ExplosiveProjectile : Projectile
{
    //[SerializeField] private float speed;
    [SerializeField] private float explosionDuration;
    //[SerializeField] private int damage;

    private Transform player;
    private Vector2 target;
    private Animator animator;
    private float explosionTime;
    private bool hasExploded;
    private bool isPulsing;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        player = GameObject.FindGameObjectWithTag("Player").transform;

        animator = GetComponent<Animator>();

        target = new Vector2(player.position.x, player.position.y);
    }

    // Update is called once per frame
    void Update() {
        transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (!hasExploded && transform.position.x == target.x && transform.position.y == target.y) {
            Debug.Log("ExplosionTime: " + Time.time);
            explosionTime = Time.time;
            hasExploded = true;
            animator.SetTrigger("TrExplode");
            //DestoryProjectile();
        }

        if(hasExploded &&  !isPulsing) {
            isPulsing = true;
            animator.SetTrigger("TrPulse");
        }

        //Debug.Log("Explosion duration: " + (Time.time - explosionTime));
        if (isPulsing && Time.time - explosionTime >= explosionDuration) {

            DestroyProjectile();
        }


        //HelperClass.GetChildByTag(transform, "Explosion");
        
    }

    protected override void OnTriggerEnter2D(Collider2D other) {
        //Keep empty for now, so that the Projectiles don't get destoryed
        
    }

    public bool IsPulsing() {
        return isPulsing;
    }

    //void DestroyProjectile() {
    //    Destroy(gameObject);
    //}
}
