
using UnityEngine;

public class KeyInteractable : InteractableObject
{
    [Header("Key Settings")]
    public string keyID = "Key_01";

    private Collider[] keyColliders;
    private Rigidbody keyRigidbody;

    private bool isPickedUp;

    void Awake()
    {
        keyColliders = GetComponentsInChildren<Collider>();
        keyRigidbody = GetComponent<Rigidbody>();
    }

    public override void Interact(PlayerInteraction player)
    {
        if (isPickedUp)
            return;

        player.TryPickupKey(this);
    }

    public void Pickup(Transform holder)
    {
        if (isPickedUp || holder == null)
            return;

        isPickedUp = true;

        foreach (Collider col in keyColliders)
        {
            col.enabled = false;
        }

        if (keyRigidbody != null)
        {
            keyRigidbody.isKinematic = true;
            keyRigidbody.useGravity = false;
        }

        transform.SetParent(holder);

        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }
}
