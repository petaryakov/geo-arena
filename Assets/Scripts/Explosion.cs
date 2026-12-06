using UnityEngine;

public class Explosion : MonoBehaviour {
    private Transform parentTransform;
    private ExplosiveProjectile parent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        parentTransform = transform.parent;
        parent = parentTransform.GetComponent<ExplosiveProjectile>();

    }

    void OnTriggerEnter2D(Collider2D other) {
        Debug.Log("====Circle colided with Tag/Name: " + other.gameObject.tag + " + other.gameObject.name");
        if (other.CompareTag("Player")) {
            Debug.Log("++++++++++Explosion hit Player");
            Player player = other.GetComponent<Player>();
            if (player != null) {
                player.TakeDamage(parent.GetDamage());
            }
        }
    }

    //void OnTriggerStay2D(Collider2D other) {

    //    Debug.Log("********Circle stays in with Tag/Name: " + other.gameObject.tag + " + other.gameObject.name");
    //    if (other.CompareTag("Player") && parent.IsPulsing()) {
    //        Debug.Log("888888888888 Explosion hit Player");
    //        Player player = other.GetComponent<Player>();
    //        if (player != null) {
    //            player.TakeDamage(parent.GetDamage());
    //        }
    //    }
    //}
}
