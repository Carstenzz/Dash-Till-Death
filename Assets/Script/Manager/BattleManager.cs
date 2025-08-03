using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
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
    [SerializeField] private AudioSource thirdAudioSource;
    [SerializeField] private AudioClip firstAudioClip;
    [SerializeField] private AudioClip secondAudioClip;
    [SerializeField] private AudioClip thirdAudioClip;
    [SerializeField] private float delayMusicStart;

    [Header("Fox Transition")]
    [SerializeField] private GameObject yellowFox;
    [SerializeField] private GameObject greyFox;
    [SerializeField] private GameObject bubble;

    [Header("Win Lose")]
    [SerializeField] private SpriteRenderer fadeSpriteRenderer;
    [SerializeField] private GameObject screenCanvas;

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

    public IEnumerator PlayerDeath()
    {
        screenCanvas.SetActive(false);

        FindAnyObjectByType<PlayerInput>().IsDead = true;

        StartCoroutine(FadeOutMusic(secondAudioSource, 2f, 1.5f, 0f));

        ScreenShake.Shake(3f, 0.5f);

        yield return new WaitForSeconds(4f);

        SceneManager.LoadScene("Lobby");

        yield break;
    }

    public IEnumerator EnemyDeath()
    {
        screenCanvas.SetActive(false);

        FindAnyObjectByType<PlayerInput>().IsWin = true;

        enemyObject.GetComponent<Animator>().Play("Death");

        ScreenShake.Shake(3f, 0.5f);

        yield return new WaitForSeconds(4f);

        SceneManager.LoadScene("Lobby");

        yield break;
    }

    public IEnumerator FoxTransition()
    {
        secondAudioSource.loop = false;

        double dspNow = AudioSettings.dspTime;
        double scheduledTime = dspNow + (secondAudioSource.clip.length - secondAudioSource.time);

        thirdAudioSource.clip = thirdAudioClip;
        thirdAudioSource.loop = true;
        thirdAudioSource.PlayScheduled(scheduledTime);

        secondAudioSource.SetScheduledEndTime(scheduledTime);

        enemyObject.transform.position = new Vector3(-7, 5, 0);
        enemyObject.GetComponent<EnemyFox>().isDead = true;
        FindAnyObjectByType<FoxSharedHealth>().isTransitioning = true;
        yield return RhythmManager.Instance.WaitForBeats(4);

        bubble.SetActive(true);

        yield return new WaitForSeconds(2.5f);

        enemyObject.transform.position = new Vector3(100, 100, 100);
        yellowFox.SetActive(true);
        greyFox.SetActive(true);

        yield return new WaitForSeconds(4f);

        bubble.SetActive(false);
        FindAnyObjectByType<FoxSharedHealth>().isTransitioning = false;

        enemyObject.SetActive(false);
    }

    public IEnumerator FoxDeath()
    {
        screenCanvas.SetActive(false);

        FindAnyObjectByType<PlayerInput>().IsWin = true;

        yellowFox.GetComponent<Animator>().Play("FoxYellowDeath");
        greyFox.GetComponent<Animator>().Play("FoxGrayDeath");

        ScreenShake.Shake(5f, 0.5f);

        yield return new WaitForSeconds(6f);

        SceneManager.LoadScene("Lobby");

        yield break;
    }

    public IEnumerator FadeOutMusic(AudioSource source, float duration, float targetPitch = 0.5f, float targetVolume = 0f)
    {
        float startPitch = source.pitch;
        float startVolume = source.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;
            source.pitch = Mathf.Lerp(startPitch, targetPitch, t);
            source.volume = Mathf.Lerp(startVolume, targetVolume, t);
            yield return null;
        }

        source.pitch = targetPitch;
        source.volume = targetVolume;
    }
}