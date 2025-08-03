using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoxBattleManager : MonoBehaviour
{
    [SerializeField] private float xAxisStartBattle;
    [SerializeField] private float yWallAxis;
    [SerializeField] private Transform wallTransform;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private GameObject enemyObject;

    [Header("Camera Settings")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Vector2 secondCameraPosition;
    [SerializeField] private float secondCameraOrto;
    [SerializeField] private float cameraMoveDuration;

    [Header("Audio Source")]
    [SerializeField] private AudioSource firstAudioSource;
    [SerializeField] private AudioSource secondAudioSource;
    [SerializeField] private AudioClip firstAudioClip;
    [SerializeField] private AudioClip secondAudioClip;
    [SerializeField] private float delayMusicStart;

    [Header("Win Lose")]
    [SerializeField] private SpriteRenderer fadeSpriteRenderer;

    private bool isPassed;
    private Coroutine cameraMoveRoutine;

    private void Awake()
    {
        //SoundSetting.Instance.ApplyVolume();
    }

    private void Update()
    {
        if (isPassed) return;

        if (playerTransform.position.x >= xAxisStartBattle)
        {
            isPassed = true;
            wallTransform.localPosition = new Vector3(wallTransform.localPosition.x, yWallAxis);

            if (mainCamera != null)
            {
                if (cameraMoveRoutine != null)
                    StopCoroutine(cameraMoveRoutine);
                cameraMoveRoutine = StartCoroutine(MoveCameraCoroutine());
            }
        }
    }

    private IEnumerator MoveCameraCoroutine()
    {
        Vector3 startPos = mainCamera.transform.position;
        Vector3 targetPos = new(secondCameraPosition.x, secondCameraPosition.y, startPos.z);

        float startOrto = mainCamera.orthographicSize;
        float targetOrto = secondCameraOrto;

        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / cameraMoveDuration;
            float smoothT = Mathf.SmoothStep(0, 1, t);

            mainCamera.transform.position = Vector3.Lerp(startPos, targetPos, smoothT);
            mainCamera.orthographicSize = Mathf.Lerp(startOrto, targetOrto, smoothT);

            yield return null;
        }

        mainCamera.transform.position = targetPos;
        mainCamera.orthographicSize = targetOrto;

        RhythmManager.Instance.StartRhythm();

        enemyObject.SetActive(true);

        yield return new WaitForSeconds(delayMusicStart);

        firstAudioSource.clip = firstAudioClip;
        firstAudioSource.Play();

        double dspNow = AudioSettings.dspTime;
        double remainingTime = firstAudioSource.clip.length - firstAudioSource.time;
        double scheduledTime = dspNow + remainingTime;

        secondAudioSource.clip = secondAudioClip;
        secondAudioSource.loop = true;
        secondAudioSource.PlayScheduled(scheduledTime);


        yield break;
    }

    private IEnumerator SecondEnemyPhase()
    {
        yield break;
    }
}
