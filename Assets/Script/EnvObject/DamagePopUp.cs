using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamagePopUp : MonoBehaviour
{

    [SerializeField] private float destroyTime;
    [SerializeField] private Vector2 offset;
    [SerializeField] private Vector2 randomizeIntensity;
    void Start()
    {
        Destroy(gameObject, destroyTime);
        transform.localPosition += (Vector3)offset;
        transform.localPosition += new Vector3(Random.Range(-randomizeIntensity.x, randomizeIntensity.x), Random.Range(-randomizeIntensity.y, randomizeIntensity.y), 0);
    }
    private void FixedUpdate()
    {
        transform.localPosition += new Vector3(0, 1f, 0) * Time.deltaTime;
    }
}
