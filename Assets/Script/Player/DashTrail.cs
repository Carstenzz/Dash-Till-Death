using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashTrail : MonoBehaviour
{
    public float fadeDuration = 0.3f;
    private SpriteRenderer sr;
    private float timer = 0f;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        timer += Time.deltaTime;
        float alpha = Mathf.Lerp(0.5f, 0f, timer / fadeDuration);
        if (sr != null)
            sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, alpha);

        if (timer >= fadeDuration)
            Destroy(gameObject);
    }

    public void Init(Vector2 direction, bool isOnBeat)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        Animator animator = GetComponent<Animator>();
        if (animator != null)
            animator.SetBool("IsOnBeat", isOnBeat);
    }
}
