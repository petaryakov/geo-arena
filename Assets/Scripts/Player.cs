using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [SerializeField] private int maxHealth;
    [SerializeField] private int currentHealth;
    [SerializeField] private int damage;
    [SerializeField] private HealthManager healthBar;
    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake() {
        rb = GetComponent<Rigidbody>();
        healthBar = GetComponentInChildren<HealthManager>();
    }

    // Update is called once per frame
    private void Start() {
        currentHealth = maxHealth;
        healthBar.UpdateHealthBar(currentHealth, maxHealth);
    }

    public void TakeDamage(int damage) {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        Debug.Log("Player took \"" + damage + "\" damage. Current Health = " + currentHealth);

        healthBar.UpdateHealthBar(currentHealth, maxHealth);
    }

    public void Heal(int heal) {
        currentHealth += heal;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        healthBar.UpdateHealthBar(currentHealth, maxHealth);
    }
}
