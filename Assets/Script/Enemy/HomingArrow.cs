using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HomingArrow : MonoBehaviour
{
    public Transform target;
    public float rotateSpeed = 10f;
    public float moveSpeed = 10f;
    public bool follow = true;
    private Vector2 fireDirection;

    public void SetTarget(Transform t) => target = t;

    public void StopFollowingAndFire()
    {
        follow = false;
        fireDirection = (target.position - transform.position).normalized;

        Destroy(gameObject, 6f);
    }

    void Update()
    {
        if (follow && target != null)
        {
            Vector2 dir = (target.position - transform.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f; 
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
        else if (!follow)
        {
            transform.Translate(fireDirection * moveSpeed * Time.deltaTime, Space.World);
        }
    }
}
