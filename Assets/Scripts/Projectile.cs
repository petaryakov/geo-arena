using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] protected float speed;
    [SerializeField] protected int damage;
    protected virtual void OnTriggerEnter2D(Collider2D other) {
        //Debug.Log("Collided Tag/Name: " + other.gameObject.tag + "/" + other.gameObject.name);
        if (!other.CompareTag("Enemy") && !other.CompareTag("Untagged")) {
            Debug.Log("Destroyed after hitting Tag/Name: " + other.gameObject.tag + "/" + other.gameObject.name);
            if (other.CompareTag("Player")) {
                Player player = other.GetComponent<Player>();
                if (player != null) {
                    player.TakeDamage(damage);
                    Destroy(gameObject);
                }
            }
            DestroyProjectile();
        }
    }

    protected void DestroyProjectile() {
        Destroy(gameObject);
    }

    public int GetDamage() {
        return damage;
    }
}
