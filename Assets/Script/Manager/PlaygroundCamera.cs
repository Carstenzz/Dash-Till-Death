using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaygroundCamera : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private AudioSource firstAudioSource;
    [SerializeField] private AudioSource secondAudioSource;
    [SerializeField] private AudioClip firstAudioClip;
    [SerializeField] private AudioClip secondAudioClip;
    [SerializeField] private float transitionSpeed;
    [SerializeField] private GameObject rhythmManager;
    [SerializeField] private float delayMusicStart;

    [Header("Room 1 Settings")]
    [SerializeField] private float room1MinX = 0f;
    [SerializeField] private float room1MaxX = 20f;
    [SerializeField] private Vector3 room1CameraPosition = new(10f, 0f, -10f);
    [SerializeField] private float room1OrthoSize = 10f;

    [Header("Room 2 Settings")]
    [SerializeField] private float room2MinX = 21f;
    [SerializeField] private float room2MaxX = 40f;
    [SerializeField] private Vector3 room2CameraPosition = new(30f, 0f, -10f);
    [SerializeField] private float room2OrthoSize = 15f;

    [Header("Room 3 Settings")]
    [SerializeField] private float room3MinX = 41f;
    [SerializeField] private float room3MaxX = 60f;
    [SerializeField] private Vector3 room3CameraPosition = new(50f, 0f, -10f);
    [SerializeField] private float room3OrthoSize = 12f;

    [Header("Room 4 Settings")]
    [SerializeField] private float room4MinX = 61f;
    [SerializeField] private float room4MaxX = 80f;
    [SerializeField] private Vector3 room4CameraPosition = new(70f, 0f, -10f);
    [SerializeField] private float room4OrthoSize = 18f;

    private Camera cam;
    private Vector3 targetPosition;
    private float targetSize;

    private bool isPassedSecondArea;

    private IEnumerator Start()
    {
        rhythmManager.SetActive(false);
        cam = GetComponent<Camera>();

        yield return new WaitForSeconds(delayMusicStart);

        firstAudioSource.clip = firstAudioClip;
        firstAudioSource.loop = true;
        firstAudioSource.Play();
    }

    private void Update()
    {
        float playerX = player.position.x;

        if (playerX >= room1MinX && playerX <= room1MaxX)
        {
            targetPosition = new Vector3(room1CameraPosition.x, room1CameraPosition.y, transform.position.z);
            targetSize = room1OrthoSize;
        }
        else if (playerX >= room2MinX && playerX <= room2MaxX)
        {
            targetPosition = new Vector3(room2CameraPosition.x, room2CameraPosition.y, transform.position.z);
            targetSize = room2OrthoSize;

            //ku pindah ke area 2
            if (!isPassedSecondArea)
            {
                isPassedSecondArea = true;
                StartCoroutine(ThirdAreaStart());
            }
        }
        else if (playerX >= room3MinX && playerX <= room3MaxX)
        {
            targetPosition = new Vector3(room3CameraPosition.x, room3CameraPosition.y, transform.position.z);
            targetSize = room3OrthoSize;

            //dipindah ke area 2
        }
        else if (playerX >= room4MinX && playerX <= room4MaxX)
        {
            targetPosition = new Vector3(room4CameraPosition.x, room4CameraPosition.y, transform.position.z);
            targetSize = room4OrthoSize;
        }

        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * transitionSpeed);
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetSize, Time.deltaTime * transitionSpeed);
    }

    private IEnumerator ThirdAreaStart()
    {
        firstAudioSource.loop = false;
        rhythmManager.SetActive(true);

        RhythmManager.Instance.StartRhythm();

        double dspNow = AudioSettings.dspTime;
        double remainingTime = firstAudioSource.clip.length - firstAudioSource.time;
        double scheduledTime = dspNow + remainingTime;

        secondAudioSource.clip = secondAudioClip;
        secondAudioSource.loop = true;
        secondAudioSource.PlayScheduled(scheduledTime);

        yield break;
    }
}