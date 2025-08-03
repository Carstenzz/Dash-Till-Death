using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField] private float interactRadius = 1f;
    [SerializeField] private LayerMask interactLayer;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            InteractWithNearbyObject();
        }
    }

    private void InteractWithNearbyObject()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position + (Vector3.up) * 0.25f, interactRadius, interactLayer);
        if (hit != null)
        {
            Interactable interactable = hit.GetComponent<Interactable>();
            if (interactable != null)
            {
                interactable.Interact();
            }
        }
    }
}