using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor.EditorTools;
using UnityEngine;

public class EnemyFox : MonoBehaviour
{
    private EnemyState currentState;

    [Header("Enemy Component")]
    [SerializeField] private Vector2 basePosition;
    [SerializeField] private Transform bossCenter;
    [SerializeField] private GameObject diamondPrefab;
    private List<Transform> diamondsTransform = new();
    private Transform player;

    [Header("Diamond Drop")]
    [SerializeField] private float floatDuration;
    [SerializeField] private float fallSpeed;
    [SerializeField] private float fallDuration;
    [SerializeField] private float spacingOffset;
    [SerializeField] private float floatHeight;
    [SerializeField] private float diamondTargetY = 7f;
    [SerializeField] private float diamondSpawnOffset = 2f;
    private Coroutine diamondDropCoroutine;

    [Header("Diamond Swipe")]
    [SerializeField] private Vector2 firstPosition;
    [SerializeField] private Vector2 secondPosition;
    [SerializeField] private int diamondCount = 5;
    [SerializeField] private float verticalSpacing = 1f;
    [SerializeField] private float swipeDuration = 1f;
    [SerializeField] private float swipeHeightOffset = 1f;
    private Coroutine diamondSwipeCoroutine;

    [Header("Diamond Burst")]
    [SerializeField] private float burstSpeed;
    [SerializeField] private float burstDuration;
    [SerializeField] private float spawnOffset;
    private Coroutine diamondBurstCoroutine;

    [Header("Enemy State")]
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

    public bool isDead;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        currentState = EnemyState.Idle;
    }

    private void Update()
    {
        if (isDead) return;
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
                StartDiamondBurstAttack();
                break;
            case 1:
                StartDiamondDropAttack();
                break;
            case 2:
                StartDiamondSwipeAttack();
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

    private void StartDiamondDropAttack()
    {
        if (diamondDropCoroutine == null)
        {
            diamondDropCoroutine = StartCoroutine(DiamondDropAttackCoroutine());
        }
    }

    private IEnumerator DiamondDropAttackCoroutine()
    {
        diamondsTransform.Clear();

        yield return RhythmManager.Instance.WaitForBeats(1);

        Vector2[] cardinalDirs = new Vector2[]
        {
        Vector2.left,
        Vector2.up,
        Vector2.right,
        Vector2.down
        };

        for (int i = 0; i < cardinalDirs.Length; i++)
        {
            yield return RhythmManager.Instance.WaitForBeats(1);
            Vector3 spawnPos = bossCenter.position + (Vector3)(cardinalDirs[i] * diamondSpawnOffset);
            GameObject diamond = Instantiate(diamondPrefab, spawnPos, Quaternion.identity);
            diamondsTransform.Add(diamond.transform);
        }

        yield return RhythmManager.Instance.WaitForBeats(2);

        Vector3 baseTopPos = new Vector3(bossCenter.position.x, diamondTargetY, bossCenter.position.z);
        Vector3[] targetPositions = new Vector3[diamondsTransform.Count];

        for (int i = 0; i < diamondsTransform.Count; i++)
        {
            float lerpT = (diamondsTransform.Count == 1) ? 0.5f : (float)i / (diamondsTransform.Count - 1);
            float xOffset = Mathf.Lerp(-spacingOffset * 1.5f, spacingOffset * 1.5f, lerpT);
            targetPositions[i] = baseTopPos + Vector3.right * xOffset;
        }

        Vector3[] startPositions = new Vector3[diamondsTransform.Count];
        for (int i = 0; i < diamondsTransform.Count; i++)
        {
            startPositions[i] = diamondsTransform[i].position;
        }

        float moveTime = 0f;
        while (moveTime < floatDuration)
        {
            moveTime += Time.deltaTime;
            float t = moveTime / floatDuration;

            for (int i = 0; i < diamondsTransform.Count; i++)
            {
                if (diamondsTransform[i] != null)
                {
                    diamondsTransform[i].position = Vector3.Lerp(startPositions[i], targetPositions[i], t);
                }
            }
            yield return null;
        }

        yield return RhythmManager.Instance.WaitForBeats(2);

        float time = 0f;
        while (time < fallDuration)
        {
            time += Time.deltaTime;

            for (int i = 0; i < diamondsTransform.Count; i++)
            {
                if (diamondsTransform[i] != null)
                {
                    diamondsTransform[i].Translate(fallSpeed * Time.deltaTime * Vector2.down, Space.World);
                }
            }
            yield return null;
        }

        foreach (Transform diamond in diamondsTransform)
        {
            if (diamond != null)
            {
                Destroy(diamond.gameObject);
            }
        }

        diamondDropCoroutine = null;
        currentState = EnemyState.Cooldown;
    }

    private void StartDiamondSwipeAttack()
    {
        if (diamondSwipeCoroutine == null) diamondSwipeCoroutine = StartCoroutine(DiamondSwipeAttackCoroutine()); 
    }

    private IEnumerator DiamondSwipeAttackCoroutine()
    {
        diamondsTransform.Clear();

        yield return RhythmManager.Instance.WaitForBeats(1);

        // 1. Spawn diamonds in a vertical line at firstPosition
        for (int i = 0; i < diamondCount; i++)
        {
            Vector3 spawnPos = (Vector3)firstPosition + Vector3.down * verticalSpacing * i;
            GameObject diamond = Instantiate(diamondPrefab, spawnPos, Quaternion.identity);
            diamondsTransform.Add(diamond.transform);
        }

        yield return RhythmManager.Instance.WaitForBeats(2);

        // 2. Swipe from firstPosition to secondPosition (maintaining relative offset)
        float swipeTime = 0f;
        Vector3[] swipeStartPositions = new Vector3[diamondsTransform.Count];
        Vector3[] swipeTargets = new Vector3[diamondsTransform.Count];

        for (int i = 0; i < diamondsTransform.Count; i++)
        {
            swipeStartPositions[i] = diamondsTransform[i].position;
            // Offset from firstPosition -> same offset from secondPosition
            Vector3 relOffset = swipeStartPositions[i] - (Vector3)firstPosition;
            swipeTargets[i] = (Vector3)secondPosition + relOffset;
        }

        while (swipeTime < swipeDuration)
        {
            swipeTime += Time.deltaTime;
            float t = swipeTime / swipeDuration;

            for (int i = 0; i < diamondsTransform.Count; i++)
            {
                if (diamondsTransform[i] != null)
                    diamondsTransform[i].position = Vector3.Lerp(swipeStartPositions[i], swipeTargets[i], t);
            }

            yield return null;
        }

        yield return RhythmManager.Instance.WaitForBeats(2);

        // 3. Move up by swipeHeightOffset
        for (int i = 0; i < diamondsTransform.Count; i++)
        {
            if (diamondsTransform[i] != null)
            {
                diamondsTransform[i].position += Vector3.up * swipeHeightOffset;
            }
        }

        yield return RhythmManager.Instance.WaitForBeats(2);

        // 4. Swipe back from secondPosition to firstPosition (maintaining relative offset)
        swipeTime = 0f;
        Vector3[] returnStartPositions = new Vector3[diamondsTransform.Count];
        Vector3[] returnTargets = new Vector3[diamondsTransform.Count];

        for (int i = 0; i < diamondsTransform.Count; i++)
        {
            returnStartPositions[i] = diamondsTransform[i].position;
            // Relative offset from secondPosition
            Vector3 relOffset = returnStartPositions[i] - (Vector3)secondPosition;
            returnTargets[i] = (Vector3)firstPosition + relOffset;
        }

        while (swipeTime < swipeDuration)
        {
            swipeTime += Time.deltaTime;
            float t = swipeTime / swipeDuration;

            for (int i = 0; i < diamondsTransform.Count; i++)
            {
                if (diamondsTransform[i] != null)
                    diamondsTransform[i].position = Vector3.Lerp(returnStartPositions[i], returnTargets[i], t);
            }

            yield return null;
        }

        yield return RhythmManager.Instance.WaitForBeats(2);

        // 5. Cleanup
        foreach (var diamond in diamondsTransform)
        {
            if (diamond != null)
                Destroy(diamond.gameObject);
        }

        diamondSwipeCoroutine = null;
        currentState = EnemyState.Cooldown;
    }

    private void StartDiamondBurstAttack()
    {
        if (diamondBurstCoroutine == null)
            diamondBurstCoroutine = StartCoroutine(DiamondBurstAttackCoroutine());
    }

    private IEnumerator DiamondBurstAttackCoroutine()
    {
        List<Vector2> directions = new List<Vector2>
    {
        Vector2.up,
        Vector2.down,
        Vector2.left,
        Vector2.right,
        (Vector2.up + Vector2.left).normalized,
        (Vector2.up + Vector2.right).normalized,
        (Vector2.down + Vector2.left).normalized,
        (Vector2.down + Vector2.right).normalized
    };

        List<Transform> bursts = new List<Transform>();
        List<Vector2> burstDirections = new List<Vector2>();

        foreach (Vector2 dir in directions)
        {
            GameObject shard = Instantiate(diamondPrefab, bossCenter.position + (Vector3)(dir * spawnOffset), Quaternion.identity);
            bursts.Add(shard.transform);
            burstDirections.Add(dir);
        }

        yield return RhythmManager.Instance.WaitForBeats(2);

        for (int i = 0; i < bursts.Count; i++)
        {
            if (bursts[i] != null)
                StartCoroutine(MoveShard(bursts[i], burstDirections[i]));
        }

        yield return new WaitForSeconds(burstDuration);
        diamondBurstCoroutine = null;
        currentState = EnemyState.Cooldown;
    }

    private IEnumerator MoveShard(Transform shard, Vector2 dir)
    {
        float timer = 0f;
        while (timer < burstDuration && shard != null)
        {
            shard.Translate(dir * burstSpeed * Time.deltaTime, Space.World);
            timer += Time.deltaTime;
            yield return null;
        }

        if (shard != null)
            Destroy(shard.gameObject);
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

    private void OnDestroy()
    {
        foreach(Transform diamond in diamondsTransform)
        {
            if (diamond != null) Destroy(diamond.gameObject);
        }
    }

}

//private void StartBeamAttack()
//{
//    if (beamCoroutine == null) beamCoroutine = StartCoroutine(BeamAttackCoroutine());
//}

//private IEnumerator BeamAttackCoroutine()
//{
//    int beamCount = Random.Range(2, 10);

//    for (int i = 0; i < beamCount; i++)
//    {
//        StartCoroutine(SpawnBeam());

//        yield return StartCoroutine(RhythmManager.Instance.WaitForBeats(2));
//    }

//    currentState = EnemyState.Cooldown;
//    beamCoroutine = null;
//}

//private IEnumerator SpawnBeam()
//{
//    float randomX = Random.Range(-20f, 20f);
//    Vector2 spawnPosition = new(randomX, 0);

//    GameObject laserBeam = Instantiate(laserBeamPrefab, spawnPosition, Quaternion.identity);

//    yield return StartCoroutine(RhythmManager.Instance.WaitForBeats(2));

//    laserBeam.tag = "EnemyAttack";
//    laserBeam.GetComponent<SpriteRenderer>().color = Color.red;

//    yield return StartCoroutine(RhythmManager.Instance.WaitForBeats(2));

//    Destroy(laserBeam);
//}