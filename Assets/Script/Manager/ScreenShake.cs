using UnityEngine;
using System.Collections;

public class ScreenShake : MonoBehaviour
{
    private static ScreenShake instance;
    private Transform cam;
    private Vector3 originalPos;

    private void Awake()
    {
        if (instance == null) instance = this;
        cam = Camera.main.transform;
        originalPos = cam.localPosition;
    }

    public static void Shake(float duration, float magnitude)
    {
        if (instance != null)
            instance.StartCoroutine(instance.ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        originalPos = cam.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            cam.localPosition = originalPos + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        cam.localPosition = originalPos;
    }
}
