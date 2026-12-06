using System;
using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    [SerializeField] private Image healthBar;

    public void UpdateHealthBar(int currentHealth, int maxHealth) {
        healthBar.fillAmount = (float)currentHealth / maxHealth;
        Debug.Log("UpdateHealthBar() currentHealth = " + currentHealth + " / maxHealth = " + maxHealth);
    }

   
}
