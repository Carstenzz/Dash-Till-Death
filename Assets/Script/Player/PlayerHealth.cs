using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private GameObject healthContainer;
    [SerializeField] private GameObject healthPrefab;
    [SerializeField] private Sprite emptyHealthPrefab;
    [SerializeField] private Sprite fullHealthPrefab;
    [SerializeField] private int maxHealth;
    [SerializeField] private bool canDie;

    [Space(5)]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float invisibleDuration;
    [SerializeField] private float pauseDuration;
    [SerializeField] private float flashInterval;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float knockbackForce;
    [SerializeField] private PlayerInput playerInput;

    [Space(5)]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip healSound;

    private int currentHealth;

    private float elapsed;

    private List<GameObject> healthIcons = new();

    private void Start()
    {
        currentHealth = maxHealth;

        for (int i = 0; i < maxHealth; i++)
        {
            GameObject healthIcon = Instantiate(healthPrefab, healthContainer.transform);
            healthIcons.Add(healthIcon);
        }

        UpdateHealthUI();
    }

    public void TakeDamageInvisible(Transform enemyTransform)
    {
        if (playerInput.IsInvisible) return;

        if (currentHealth > 0)
        {
            currentHealth--;
        }

        audioSource.PlayOneShot(hitSound);

        ApplyKnockback(enemyTransform.position);

        StartCoroutine(InvisibleDelay());
        //StartCoroutine(HitStop());
        ScreenShake.Shake(0.05f, 0.1f);
        UpdateHealthUI();

        if (canDie && currentHealth <= 0)
        {
            StartCoroutine(FindObjectOfType<BattleManager>().PlayerDeath());
        }
    }

    public void TakeDamageDash()
    {
        if (currentHealth > 0)
        {
            currentHealth--;
        }

        if (canDie && currentHealth <= 0)
        {
            StartCoroutine(FindObjectOfType<BattleManager>().PlayerDeath());
        }

        UpdateHealthUI();
    }

    private void Heal()
    {
        if (currentHealth < maxHealth)
        {
            currentHealth += 1;
            if (currentHealth > maxHealth)
            {
                currentHealth = maxHealth;
            }
        }

        audioSource.PlayOneShot(healSound);

        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        for (int i = 0; i < maxHealth; i++)
        {
            if (i >= currentHealth) healthIcons[i].GetComponent<Image>().sprite = emptyHealthPrefab;
            else healthIcons[i].GetComponent<Image>().sprite = fullHealthPrefab;
        }
    }

    private IEnumerator InvisibleDelay()
    {
        playerInput.IsInvisible = true;

        elapsed = 0f;
        while (elapsed < invisibleDuration)
        {
            Color color = spriteRenderer.color;
            color.a = (color.a == 0.8f) ? 0.3f : 0.8f;
            spriteRenderer.color = color;

            yield return new WaitForSeconds(flashInterval);
            elapsed += flashInterval;
        }

        Color resetColor = spriteRenderer.color;
        resetColor.a = 1f;
        spriteRenderer.color = resetColor;
        playerInput.IsInvisible = false;
    }

    private void ApplyKnockback(Vector2 sourcePosition)
    {
        Vector2 knockDirection = (rb.position - sourcePosition).normalized;

        float xDir = Mathf.Sign(knockDirection.x);
        Vector2 finalDirection = new Vector2(xDir, 1f).normalized;

        rb.velocity = Vector2.zero;
        rb.AddForce(finalDirection * knockbackForce, ForceMode2D.Impulse);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Orb"))
        {
            Heal();           
            Destroy(collision.gameObject);
        }
    }
}
