using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Platform : MonoBehaviour
{

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private BoxCollider2D boxCollider;
    [SerializeField] private string activeLayerName;

    private bool isActive = true;
    private int originalLayer;
    private int noneLayer;

    private void Awake()
    {
        originalLayer = LayerMask.NameToLayer(activeLayerName);
        noneLayer = LayerMask.NameToLayer("Default");
    }

    public void TogglePlatform()
    {

        StartCoroutine(TogglePlatformCoroutine());
    }

    private IEnumerator TogglePlatformCoroutine()
    {
        if (isActive)
        {
            for (int i = 0; i < 2; i++)
            {
                SetAlpha(0.25f);
                yield return new WaitForSeconds(0.1f);
                SetAlpha(1f);
                yield return new WaitForSeconds(0.1f);
            }

            SetAlpha(0.5f);
            boxCollider.isTrigger = true;
            gameObject.layer = noneLayer;
        }
        else
        {
            for (int i = 0; i < 2; i++)
            {
                SetAlpha(1f);
                yield return new WaitForSeconds(0.1f);
                SetAlpha(0.25f);
                yield return new WaitForSeconds(0.1f);
            }

            SetAlpha(1f);
            boxCollider.isTrigger = false;
            gameObject.layer = originalLayer;
        }

        isActive = !isActive;
    }

    private void SetAlpha(float alpha)
    {
        Color c = spriteRenderer.color;
        c.a = alpha;
        spriteRenderer.color = c;
    }
}
