using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IrisMovement : MonoBehaviour
{
    public GameObject player;
    public GameObject eye;
    public float offset = 0.3f;

    // Update is called once per frame
    void Update()
    {
        Vector3 direction = (player.transform.position - transform.position) /10;
        if(direction.magnitude > 1)
        {
            direction.Normalize();
        }
        transform.position = eye.transform.position + direction * offset;
    }
}
