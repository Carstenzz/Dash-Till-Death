using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class EnemyHealth : MonoBehaviour
{
    [Header("Enemy Component")]
    [SerializeField] private float maxHealth;
    private float currentHealth;

    [Header("Health UI")]
    [SerializeField] private Image healthBarFill;

    [Header("Spawn Orb")]
    [SerializeField] private SpriteRenderer spawnAreaSprite;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private GameObject prefabOrb;
    [SerializeField] private float orbLifetime;
    private float spawnTimer;

    [Header("Damage Pop-up")]
    [SerializeField] private GameObject popUpTextPrefab;

    [Header("Tutorial")]
    [SerializeField] private bool isTutorialEnemy;

    [Header("Special Fox")]
    [SerializeField] private bool isFox;
    [SerializeField] private FoxSharedHealth foxSharedHealth;
    private bool isPhaseTwo;

    private void Awake()
    {
        if (isFox) return;
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    private void Update()
    {
        if (isTutorialEnemy) return;

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= orbLifetime)
        {
            spawnTimer = 0f;
            SpawnOrbWithoutMoving();    
        }
    }

    public void TakeDamage(float damage)
    {

        if (isFox && !foxSharedHealth.isTransitioning)
        {
            foxSharedHealth.TakeDamage(damage);
            if (foxSharedHealth.GetCurrentHealth() <= foxSharedHealth.GetMaxHealth() / 2 && !foxSharedHealth.isPhaseTwo)
            {
                foxSharedHealth.isPhaseTwo = true;
                StartCoroutine(FindObjectOfType<BattleManager>().FoxTransition());
            } 

            if (foxSharedHealth.GetCurrentHealth() <= 0f)
            {
                StartCoroutine(FindObjectOfType<BattleManager>().EnemyDeath());
            }

            if (foxSharedHealth.GetCurrentHealth() > 0f) SpawnOrb() ;
        }

        GameObject popUpText = Instantiate(popUpTextPrefab, transform.position, Quaternion.identity);
        popUpText.GetComponent<TextMeshPro>().text = damage.ToString();
        popUpText.transform.localScale = new Vector3((1f + damage / 50f), (1f + damage / 50f), 1);

        if (isFox) return;

        currentHealth -= damage;
        if (currentHealth > 0f) SpawnOrb();

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            StartCoroutine(FindObjectOfType<BattleManager>().EnemyDeath());
        }
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        if (healthBarFill != null)
            healthBarFill.fillAmount = currentHealth / maxHealth;
    }

    private void SpawnOrb()
    {
        int orbCount = Random.Range(1, 4);
        for (int i = 0; i < orbCount; i++)
        {
            SpawnOrbToRandomPoint();
        }
    }

    private Vector2 GetValidSpawnPosition()
    {
        const int maxAttempts = 10;

        Bounds bounds = spawnAreaSprite.bounds;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            float x = Random.Range(bounds.min.x, bounds.max.x);
            float y = Random.Range(bounds.min.y, bounds.max.y);
            Vector2 point = new(x, y);

            Collider2D hit = Physics2D.OverlapCircle(point, 0.5f, groundLayer);
            if (hit == null)
            {
                return point;
            }
        }

        return transform.position;
    }

    private void SpawnOrbToRandomPoint()
    {
        Vector3 spawnPos = transform.position;
        Vector3 targetPos = GetValidSpawnPosition();

        GameObject orb = Instantiate(prefabOrb, spawnPos, Quaternion.identity);
        StartCoroutine(MoveOrbToPosition(orb, targetPos));
    }

    private void SpawnOrbWithoutMoving()
    {
        Vector3 targetPos = GetValidSpawnPosition();

        GameObject orb = Instantiate(prefabOrb, targetPos, Quaternion.identity);
        orb.tag = "Orb";

        Destroy(orb, orbLifetime);
    } 

    private IEnumerator MoveOrbToPosition(GameObject orb, Vector3 target)
    {
        float duration = 0.5f;
        float elapsed = 0f;

        SpriteRenderer orbSpriteRenderer = orb.GetComponent<SpriteRenderer>();
        Vector3 start = orb.transform.position;

        while (elapsed < duration)
        {
            orb.transform.position = Vector3.Lerp(start, target, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        orb.transform.position = target;
        orb.tag = "Orb"; 

        Destroy(orb, orbLifetime); 
    }
}
