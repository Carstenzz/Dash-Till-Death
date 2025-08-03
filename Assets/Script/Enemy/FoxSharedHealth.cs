using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FoxSharedHealth : MonoBehaviour
{
    [Header("Enemy Component")]
    [SerializeField] private float maxHealth;
    private float currentHealth;

    [Header("Health UI")]
    [SerializeField] private Image healthBarFill;

    public bool isTransitioning;
    public bool isPhaseTwo;
    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    public void TakeDamage(float damage)
    {
        if (isTransitioning) return;

        currentHealth -= damage;

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            StartCoroutine(FindObjectOfType<BattleManager>().FoxDeath());
        }
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        if (healthBarFill != null)
            healthBarFill.fillAmount = currentHealth / maxHealth;
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    public float GetMaxHealth()
    {
        return maxHealth;
    }
}
