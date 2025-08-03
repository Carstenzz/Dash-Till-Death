using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RhythmManager : MonoBehaviour
{
    public static RhythmManager Instance;

    [Header("Beat Settings")]
    [SerializeField] private float beatInterval;  
    [SerializeField] private float beatWindow;

    [Header("UI References")]
    [SerializeField] private GameObject indicatorPrefabLeft;
    [SerializeField] private GameObject indicatorPrefabRight;
    [SerializeField] private RectTransform indicatorParent;
    [SerializeField] private int previewBeats = 4;
    [SerializeField] private Image centerBeat;

    public event Action OnBeatEvent;

    private float timer;
    private bool hasStarted;

    private Vector2 leftStart;
    private Vector2 rightStart;

    private Coroutine beatShakeRoutine;
    private RectTransform centerBeatRect;

    private class IndicatorPair
    {
        public RectTransform left;
        public RectTransform right;
        public float progress;
    }

    private readonly List<IndicatorPair> activeIndicators = new();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }else
        {
            Destroy(this);
        }

        centerBeatRect = centerBeat.GetComponent<RectTransform>();
    }

    private IEnumerator Start()
    {
        yield return null;

        float parentWidth = indicatorParent.rect.width;
        leftStart = new Vector2(-parentWidth / 2f, 0f);
        rightStart = new Vector2(parentWidth / 2f, 0f);
    }

    private void Update()
    {
        if (!hasStarted) return;

        timer += Time.deltaTime;
        if (timer >= beatInterval)
        {
            timer -= beatInterval;
            OnBeatEvent?.Invoke();
            SpawnIndicatorPair(previewBeats);
        }

        UpdateIndicators();
    }

    void SpawnIndicatorPair(int beatsAhead)
    {
        GameObject leftObj = Instantiate(indicatorPrefabLeft, indicatorParent);
        GameObject rightObj = Instantiate(indicatorPrefabRight, indicatorParent);

        RectTransform leftRect = leftObj.GetComponent<RectTransform>();
        RectTransform rightRect = rightObj.GetComponent<RectTransform>();

        if (leftRect == null || rightRect == null)
        {
            return;
        }

        leftRect.anchoredPosition = leftStart;
        rightRect.anchoredPosition = rightStart;

        activeIndicators.Add(new IndicatorPair
        {
            left = leftRect,
            right = rightRect,
            progress = (float)(previewBeats - beatsAhead) / previewBeats
        });

        centerBeat.rectTransform.SetAsLastSibling();
    }

    void UpdateIndicators()
    {
        float deltaProgress = Time.deltaTime / (beatInterval * previewBeats);

        for (int i = activeIndicators.Count - 1; i >= 0; i--)
        {
            IndicatorPair indicator = activeIndicators[i];
            indicator.progress += deltaProgress;

            indicator.left.anchoredPosition = Vector2.Lerp(leftStart, Vector2.zero, indicator.progress);
            indicator.right.anchoredPosition = Vector2.Lerp(rightStart, Vector2.zero, indicator.progress);

            if (indicator.progress >= 1f)
            {
                Destroy(indicator.left.gameObject);
                Destroy(indicator.right.gameObject);
                activeIndicators.RemoveAt(i);
            }
        }

        if (beatInterval - timer <= beatWindow)
        {
            PlayBeatShake();
        }
    }

    public bool IsOnBeat()
    {
        if (!hasStarted) return false;
        else return (timer <= beatWindow) || (beatInterval - timer <= beatWindow);
    }

    public void SetBeatTimer(float value)
    {
        timer = value % beatInterval;
    }

    public IEnumerator WaitForBeats(int beatCount)
    {
        int count = 0;
        void BeatHandler() => count++;

        OnBeatEvent += BeatHandler;
        yield return new WaitUntil(() => count >= beatCount);
        OnBeatEvent -= BeatHandler;
    }

    public void StartRhythm()
    {
        hasStarted = true;
    }

    public void PlayBeatShake()
    {
        if (beatShakeRoutine != null)
            StopCoroutine(beatShakeRoutine);
        beatShakeRoutine = StartCoroutine(BeatShakeCoroutine());
    }

    private IEnumerator BeatShakeCoroutine()
    {
        float shakeTime = 0.15f;  // duration of shake
        float elapsed = 0f;
        Vector3 originalScale = Vector3.one;
        Vector3 targetScale = originalScale * 1.25f; // How much it "beats"

        // Scale up
        while (elapsed < shakeTime * 0.5f)
        {
            centerBeatRect.localScale = Vector3.Lerp(originalScale, targetScale, elapsed / (shakeTime * 0.5f));
            elapsed += Time.unscaledDeltaTime; // UI: use unscaled for accuracy
            yield return null;
        }
        // Scale down
        elapsed = 0f;
        while (elapsed < shakeTime * 0.5f)
        {
            centerBeatRect.localScale = Vector3.Lerp(targetScale, originalScale, elapsed / (shakeTime * 0.5f));
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        centerBeatRect.localScale = originalScale;
    }
}