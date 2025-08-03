using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyTriangle : MonoBehaviour
{
    private EnemyState currentState;

    [Header("Enemy Component")]
    [SerializeField] private Vector2 basePosition;
    [SerializeField] private PolygonCollider2D triangleCollider;
    [SerializeField] private Transform bossCenter;
    [SerializeField] private Animator animator;
    private Transform player;

    [Header("Wave Attack")]
    [SerializeField] private GameObject wavePrefab;
    [SerializeField] private float waveSpeed;
    [SerializeField] private float waveDuration;
    [SerializeField] private float spawnOffset;
    [SerializeField] private float angleOffset;
    [SerializeField] private float secondAngleOffset;
    private Coroutine waveCoroutine;

    [Header("Time Bomb")]
    [SerializeField] private GameObject timeBombPrefab;
    private Coroutine timeBombCoroutine;

    [Header("Arrow Attack")]
    [SerializeField] private Vector2[] arrowSpawnPoints;
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private float arrowSpeed = 10f;
    private Coroutine arrowCoroutine;

    [Header("Enemy States")]
    [SerializeField] private float idleTime;
    [SerializeField] private float cooldownTime;

    [Header("Moving")]
    [SerializeField] private SpriteRenderer movementArea;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float ambientMoveCheckInterval = 0.5f;
    [SerializeField][Range(0f, 1f)] private float ambientMoveChance = 0.1f;
    private Coroutine moveCoroutine;
    private float ambientMoveTimer;
    private bool isMoving;

    private float idleTimer;
    private float cooldownTimer;
    private int currentAttack;

    private float spawnDelayTimer;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        currentState = EnemyState.Idle;
    }

    private void Update()
    {
        if (spawnDelayTimer < 4f)
        {
            spawnDelayTimer += Time.deltaTime;
            return;
        }

        switch (currentState)
        {
            case EnemyState.Idle:
                HandleIdle();
                break;
            case EnemyState.Attacking:
                HandleAttack();
                break;
            case EnemyState.Cooldown:
                HandleCooldown();
                break;
        }

        if (currentState != EnemyState.Attacking && !isMoving)
        {
            ambientMoveTimer += Time.deltaTime;
            if (ambientMoveTimer >= ambientMoveCheckInterval)
            {
                ambientMoveTimer = 0f;

                if (Random.value < ambientMoveChance)
                {
                    MoveToRandomPoint();
                }
            }
        }
    }

    private void HandleIdle()
    {
        idleTimer += Time.deltaTime;
        if (idleTimer >= idleTime)
        {
            idleTimer = 0f;
            currentAttack = Random.Range(0, 3);

            if (moveCoroutine != null)
            {
                StopCoroutine(moveCoroutine);
                moveCoroutine = null;
                isMoving = false;
            }
            currentState = EnemyState.Attacking;
        }
    }

    private void HandleAttack()
    {
        switch (currentAttack)
        {
            case 0:
                StartWaveAttack();
                break;
            case 1:
                StartTimeBombAttack();
                break;
            case 2:
                StartArrowAttack();
                break;
        }
    }

    private void HandleCooldown()
    {
        cooldownTimer += Time.deltaTime;
        if (cooldownTimer >= cooldownTime)
        {
            cooldownTimer = 0f;
            currentState = EnemyState.Idle;
        }
    }

    private void StartWaveAttack()
    {
        if (waveCoroutine == null) waveCoroutine = StartCoroutine(WaveAttackCoroutine());
    }

    private IEnumerator WaveAttackCoroutine()
    {
        Vector3 leftSpawn = bossCenter.position + Vector3.left * spawnOffset;
        Vector3 rightSpawn = bossCenter.position + Vector3.right * spawnOffset;
        Vector3 bottomSpawn = bossCenter.position + Vector3.down * spawnOffset;

        yield return RhythmManager.Instance.WaitForBeats(2);

        // First set: top left, top right, down
        for (int i = 0; i < 3; i++)
        {
            GameObject leftWave = Instantiate(wavePrefab, leftSpawn, Quaternion.Euler(0, 0, angleOffset));
            GameObject rightWave = Instantiate(wavePrefab, rightSpawn, Quaternion.Euler(0, 0, -angleOffset));
            GameObject bottomWave = Instantiate(wavePrefab, bottomSpawn, Quaternion.Euler(0, 0, 180));

            yield return RhythmManager.Instance.WaitForBeats(2);

            var color = new Color(0.785f, 0.295f, 0.785f, 1f);
            leftWave.GetComponent<SpriteRenderer>().color = color;
            rightWave.GetComponent<SpriteRenderer>().color = color;
            bottomWave.GetComponent<SpriteRenderer>().color = color;

            Vector2 leftDir = leftWave.transform.up;
            Vector2 rightDir = rightWave.transform.up;
            Vector2 bottomDir = bottomWave.transform.up;

            StartCoroutine(MoveWave(leftWave.transform, leftDir));
            StartCoroutine(MoveWave(rightWave.transform, rightDir));
            StartCoroutine(MoveWave(bottomWave.transform, bottomDir));
        }

        yield return RhythmManager.Instance.WaitForBeats(2);

        for (int i = 0; i < 3; i++)
        {
            Vector3 bottomLeftSpawn = bossCenter.position + (Vector3.left + Vector3.down).normalized * spawnOffset;
            Vector3 bottomRightSpawn = bossCenter.position + (Vector3.right + Vector3.down).normalized * spawnOffset;
            Vector3 topSpawn = bossCenter.position + Vector3.up * spawnOffset;

            GameObject bottomLeftWave = Instantiate(wavePrefab, bottomLeftSpawn, Quaternion.Euler(0, 0, secondAngleOffset));
            GameObject bottomRightWave = Instantiate(wavePrefab, bottomRightSpawn, Quaternion.Euler(0, 0, -secondAngleOffset));
            GameObject topWave = Instantiate(wavePrefab, topSpawn, Quaternion.Euler(0, 0, 0));

            yield return RhythmManager.Instance.WaitForBeats(2);

            //var color = new Color(0.785f, 0.295f, 0.785f, 1f);
            //bottomLeftWave.GetComponent<SpriteRenderer>().color = color;
            //bottomRightWave.GetComponent<SpriteRenderer>().color = color;
            //topWave.GetComponent<SpriteRenderer>().color = color;

            Vector2 bottomLeftDir = bottomLeftWave.transform.up;
            Vector2 bottomRightDir = bottomRightWave.transform.up;
            Vector2 topDir = topWave.transform.up;

            StartCoroutine(MoveWave(bottomLeftWave.transform, bottomLeftDir));
            StartCoroutine(MoveWave(bottomRightWave.transform, bottomRightDir));
            StartCoroutine(MoveWave(topWave.transform, topDir));
        }

        yield return new WaitForSeconds(waveDuration * 3);
        waveCoroutine = null;
        currentState = EnemyState.Cooldown;
    }

    private IEnumerator MoveWave(Transform wave, Vector2 dir)
    {
        float timer = 0f;

        while (timer < waveDuration && wave != null)
        {
            wave.Translate(Time.deltaTime * waveSpeed * dir, Space.World);
            timer += Time.deltaTime;
            yield return null;
        }

        if (wave != null)
            Destroy(wave.gameObject);
    }

    private void StartTimeBombAttack()
    {
        if (timeBombCoroutine == null) timeBombCoroutine = StartCoroutine(TimeBombAttackCoroutine());
    }

    private IEnumerator TimeBombAttackCoroutine()
    {
        animator.SetBool("isTelegraphing", true);
        yield return RhythmManager.Instance.WaitForBeats(1);

        for (int i = 0; i < 9; i++)
        {
            StartCoroutine(SpawnAndExplodeTimeBomb());
            yield return RhythmManager.Instance.WaitForBeats(2);
        }

        timeBombCoroutine = null;
        currentState = EnemyState.Cooldown;

        animator.SetBool("isTelegraphing", false); 
    }

    private IEnumerator SpawnAndExplodeTimeBomb()
    {
        Vector3 targetPos = player.position + Vector3.up * 1f;

        GameObject bomb = Instantiate(timeBombPrefab, targetPos, Quaternion.identity);

        yield return RhythmManager.Instance.WaitForBeats(1);

        bomb.GetComponent<Animator>().SetBool("isTriggered", true);

        yield return RhythmManager.Instance.WaitForBeats(1);

        bomb.tag = "EnemyAttack";

        yield return RhythmManager.Instance.WaitForBeats(2);

        bomb.tag = "Untagged";

        yield return RhythmManager.Instance.WaitForBeats(2);
        Destroy(bomb);
    }

    private void StartArrowAttack()
    {
        if (arrowCoroutine == null)
        {
            arrowCoroutine = StartCoroutine(ArrowAttackCoroutine());
        }
    }

    private IEnumerator ArrowAttackCoroutine()
    {
        List<HomingArrow> arrows = new List<HomingArrow>();

        foreach (Vector2 spawnPos in arrowSpawnPoints)
        {
            yield return RhythmManager.Instance.WaitForBeats(1);
            GameObject arrowObj = Instantiate(arrowPrefab, spawnPos, Quaternion.identity);
            HomingArrow arrowScript = arrowObj.GetComponent<HomingArrow>();
            arrows.Add(arrowScript);
            arrowScript.SetTarget(player.transform);
            arrowScript.moveSpeed = arrowSpeed;
        }

        yield return RhythmManager.Instance.WaitForBeats(4);

        foreach (var arrow in arrows)
        {
            yield return RhythmManager.Instance.WaitForBeats(1);
            arrow.StopFollowingAndFire();
        }

        arrowCoroutine = null;
        yield return new WaitForSeconds(3f); 
        currentState = EnemyState.Cooldown;
    }

    private Vector2 GetRandomPointInMovementArea()
    {
        Bounds bounds = movementArea.bounds;

        float randomX = Random.Range(bounds.min.x, bounds.max.x);
        float randomY = Random.Range(bounds.min.y, bounds.max.y);

        return new Vector2(randomX, randomY);
    }

    private void MoveToRandomPoint()
    {
        Vector2 targetPos = GetRandomPointInMovementArea();
        moveCoroutine = StartCoroutine(MoveToPositionCoroutine(targetPos));
    }

    private IEnumerator MoveToPositionCoroutine(Vector2 targetPos)
    {
        isMoving = true;

        while (Vector3.Distance(transform.position, targetPos) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
            yield return null;
        }

        isMoving = false;
    }
}

