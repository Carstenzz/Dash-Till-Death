using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public class EnemyTheEye : MonoBehaviour
{
    private EnemyState currentState;

    [Header("Enemy Component")]
    [SerializeField] private Vector2 basePosition;
    [SerializeField] private Transform bossCenter;
    private Transform player;

    [Header("Missile Attack")]
    [SerializeField] private GameObject missilePrefab;
    [SerializeField] private float missileSpeed = 10f;
    [SerializeField] private float spawnRadius = 2f;
    private Coroutine missileCoroutine;
    private readonly List<GameObject> spawnedMissiles = new();

    [Header("Spiral Attack")]
    [SerializeField] private GameObject spiralProjectilePrefab;
    [SerializeField] private float spiralDuration = 3f;
    [SerializeField] private float spiralSpeed = 2f;       
    [SerializeField] private float spiralAngleSpeed = 180f; 
    [SerializeField] private float scaleSpeed = 0.5f;
    [SerializeField] private float spiralOffset = 4.5f;
    private Coroutine spiralCoroutine;

    [Header("Orbit Attack")]
    [SerializeField] private GameObject orbitingEyePrefab;
    [SerializeField] private Vector2 firstOrbitArea;
    [SerializeField] private Vector2 secondOrbitArea;
    [SerializeField] private float orbitRadius;
    [SerializeField] private float orbitSpeed;
    [SerializeField] private float pushOutSpeed;
    [SerializeField] private float orbitDuration;
    [SerializeField] private float bossSpeed = 5f;
    [SerializeField] private float pushOutDistance = 3f;
    [SerializeField] private float pushWaitingTime = 3f;
    private List<Transform> orbitingEyes = new();
    private List<float> orbitingEyesAngles = new();
    private Coroutine orbitCoroutine;
    private Coroutine orbitEyesCoroutine;
    private bool orbitingActive;
    private float orbitBaseTime;

    [Header("Moving")]
    [SerializeField] private SpriteRenderer movementArea;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float ambientMoveCheckInterval = 0.5f;
    [SerializeField][Range(0f, 1f)] private float ambientMoveChance = 0.1f;
    private Coroutine moveCoroutine;
    private float ambientMoveTimer;
    private bool isMoving;

    [Header("Enemy States")]
    [SerializeField] private float idleTime;
    [SerializeField] private float cooldownTime;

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
            currentState = EnemyState.Attacking;
        }
    }

    private void HandleAttack()
    {
        switch (currentAttack)
        {
            case 0:
                StartMissileAttack();
                break;
            case 1:
                StartSpiralAttack();
                break;
            case 2:
                StartOrbitAttack();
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

    private void StartMissileAttack()
    {
        if (missileCoroutine == null) missileCoroutine = StartCoroutine(MissileAttackCoroutine());
    }

    private IEnumerator MissileAttackCoroutine()
    {
        spawnedMissiles.Clear();
        Vector2[] spawnOffsets = new Vector2[]
        {
        new(1, 0),
        new(0.5f, 0.87f),
        new(-0.5f, 0.87f),
        new(-1, 0),
        new(-0.5f, -0.87f),
        new(0.5f, -0.87f)
        };

        int spawnIndex = 0;
        while (spawnIndex < spawnOffsets.Length)
        {

            yield return RhythmManager.Instance.WaitForBeats(2);

            for (int i = 0; i < 2 && spawnIndex < spawnOffsets.Length; i++, spawnIndex++)
            {
                Vector2 spawnPos = (Vector2)bossCenter.position + spawnOffsets[spawnIndex] * spawnRadius;
                GameObject missile = Instantiate(missilePrefab, spawnPos, Quaternion.identity);
                spawnedMissiles.Add(missile);
            }
        }

        yield return RhythmManager.Instance.WaitForBeats(2);

        foreach (GameObject missile in spawnedMissiles)
        {
            if (missile != null && player != null)
            {
                Vector2 dir = (player.position - missile.transform.position).normalized;

                missile.transform.up = dir;

                StartCoroutine(LaunchMissile(missile.transform, dir));

                yield return RhythmManager.Instance.WaitForBeats(1);
            }
        }

        missileCoroutine = null;
        currentState = EnemyState.Cooldown;
    }

    private IEnumerator LaunchMissile(Transform missile, Vector2 dir)
    {
        while (missile != null)
        {
            missile.Translate(missileSpeed * Time.deltaTime * dir, Space.World);
            yield return null;
        }

        yield return new WaitForSeconds(5f);

        if (missile != null)
        {
            Destroy(missile.gameObject);
        }
    }

    private void StartSpiralAttack()
    {
        if (spiralCoroutine == null)
            spiralCoroutine = StartCoroutine(SpiralAttackCoroutine());
    }

    private IEnumerator SpiralAttackCoroutine()
    {
        Vector2 leftOffset = Vector2.left * spiralOffset;
        Vector2 rightOffset = Vector2.right * spiralOffset;

        yield return RhythmManager.Instance.WaitForBeats(2);

        GameObject leftProj = Instantiate(spiralProjectilePrefab, bossCenter.position + (Vector3)leftOffset, Quaternion.identity);
        yield return RhythmManager.Instance.WaitForBeats(1);
        GameObject rightProj = Instantiate(spiralProjectilePrefab, bossCenter.position + (Vector3)rightOffset, Quaternion.identity);

        yield return RhythmManager.Instance.WaitForBeats(2);

        StartCoroutine(MoveSpiral(leftProj.transform)); 
        StartCoroutine(MoveSpiral(rightProj.transform));  

        yield return new WaitForSeconds(spiralDuration); 

        spiralCoroutine = null;
        currentState = EnemyState.Cooldown;
    }

    private IEnumerator MoveSpiral(Transform proj)
    {
        if (proj == null) yield break;

        Vector3 center = bossCenter.position;
        Vector2 startOffset = (Vector2)(proj.position - center);

        float radius = startOffset.magnitude;
        float angle = Mathf.Atan2(startOffset.y, startOffset.x) * Mathf.Rad2Deg;

        float timer = 0f;

        while (timer < spiralDuration && proj != null)
        {
            angle += spiralAngleSpeed * Time.deltaTime;
            radius += spiralSpeed * Time.deltaTime;

            float rad = angle * Mathf.Deg2Rad;
            Vector2 offset = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * radius;
            proj.position = center + (Vector3)offset;

            proj.localScale += scaleSpeed * Time.deltaTime * Vector3.one;

            timer += Time.deltaTime;
            yield return null;
        }

        if (proj != null)
            Destroy(proj.gameObject);
    }

    private void StartOrbitAttack()
    {
        if (orbitCoroutine == null)
            orbitCoroutine = StartCoroutine(OrbitAttackCoroutine());
    }

    private IEnumerator OrbitAttackCoroutine()
    {
        yield return MoveBossToPosition(firstOrbitArea);
        yield return SpawnOrbitingEyes();

        yield return RhythmManager.Instance.WaitForBeats(1);

        orbitingActive = true;
        orbitEyesCoroutine = StartCoroutine(EyesOrbitCoroutine());

        yield return RhythmManager.Instance.WaitForBeats(4);

        yield return MoveBossToPosition(secondOrbitArea);

        yield return RhythmManager.Instance.WaitForBeats(2);

        yield return ExpandEyesOutward(bossCenter.position);

        yield return RhythmManager.Instance.WaitForBeats(2);

        yield return MoveBossToPosition(firstOrbitArea);

        yield return RhythmManager.Instance.WaitForBeats(4);

        yield return ExpandEyesOutward(bossCenter.position);

        orbitingActive = false;
        if (orbitEyesCoroutine != null) StopCoroutine(orbitEyesCoroutine);

        foreach (Transform eye in orbitingEyes)
        {
            if (eye != null)
                Destroy(eye.gameObject);
        }
        orbitingEyes.Clear();

        orbitCoroutine = null;
        currentState = EnemyState.Cooldown;
    }

    private IEnumerator SpawnOrbitingEyes()
    {
        orbitingEyes.Clear();
        orbitingEyesAngles.Clear();
        float bossScale = bossCenter.localScale.x;
        for (int i = 0; i < 8; i++)
        {
            yield return RhythmManager.Instance.WaitForBeats(1);
            float angle = i * 360f / 8f;
            orbitingEyesAngles.Add(angle); 
            float rad = angle * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * (orbitRadius / bossScale);

            GameObject eye = Instantiate(orbitingEyePrefab, bossCenter);
            eye.transform.localScale = Vector3.one / bossScale;
            eye.transform.localPosition = offset;
            orbitingEyes.Add(eye.transform);
        }
        orbitBaseTime = Time.time; 
    }

    private IEnumerator EyesOrbitCoroutine()
    {
        while (orbitingActive)
        {
            MoveEyesInCircle();
            yield return null;
        }
    }

    private void MoveEyesInCircle()
    {
        float time = Time.time - orbitBaseTime; 
        int count = orbitingEyes.Count;
        float bossScale = bossCenter.localScale.x;

        for (int i = 0; i < count; i++)
        {
            float angle = orbitingEyesAngles[i] + (time * orbitSpeed);
            float rad = angle * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * (orbitRadius / bossScale);
            if (orbitingEyes[i] != null)
                orbitingEyes[i].localPosition = offset;
        }
    }

    private IEnumerator MoveBossToPosition(Vector2 target)
    {
        Vector2 start = bossCenter.position;
        float distance = Vector2.Distance(start, target);
        if (distance == 0f) yield break;

        float timer = 0f;
        float duration = distance / bossSpeed;

        while (timer < duration)
        {
            bossCenter.position = Vector2.Lerp(start, target, timer / duration);
            timer += Time.deltaTime;
            yield return null;
        }
        bossCenter.position = target;
    }

    private IEnumerator ExpandEyesOutward(Vector2 orbitCenter)
    {
        orbitingActive = false;
        float pushDuration = 0.5f;
        float returnDuration = 0.5f;
        float timer = 0f;

        List<Vector2> startPositions = orbitingEyes.Select(t => (Vector2)t.position).ToList();
        List<Vector2> pushDirs = orbitingEyes.Select(t => ((Vector2)t.position - orbitCenter).normalized).ToList();

        List<Vector2> endPositions = startPositions
            .Zip(pushDirs, (start, dir) => start + dir * pushOutDistance)
            .ToList();

        while (timer < pushDuration)
        {
            float t = timer / pushDuration;
            for (int i = 0; i < orbitingEyes.Count; i++)
            {
                if (orbitingEyes[i] != null)
                    orbitingEyes[i].position = Vector2.Lerp(startPositions[i], endPositions[i], t);
            }
            timer += Time.deltaTime;
            yield return null;
        }

        for (int i = 0; i < orbitingEyes.Count; i++)
        {
            if (orbitingEyes[i] != null)
                orbitingEyes[i].position = endPositions[i];
        }

        yield return new WaitForSeconds(pushWaitingTime);

        timer = 0f;
        while (timer < returnDuration)
        {
            float t = timer / returnDuration;
            for (int i = 0; i < orbitingEyes.Count; i++)
            {
                if (orbitingEyes[i] != null)
                    orbitingEyes[i].position = Vector2.Lerp(endPositions[i], startPositions[i], t);
            }
            timer += Time.deltaTime;
            yield return null;
        }
        for (int i = 0; i < orbitingEyes.Count; i++)
        {
            if (orbitingEyes[i] != null)
                orbitingEyes[i].position = startPositions[i];
        }
        orbitingActive = true;
        yield return RhythmManager.Instance.WaitForBeats(4);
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
