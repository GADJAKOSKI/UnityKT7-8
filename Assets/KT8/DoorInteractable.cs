

using UnityEngine;

public class DoorInteractable : InteractableObject
{
    [Header("Door Settings")]
    public string requiredKeyID = "Key_01";

    [Header("Door Pivot")]
    public Transform doorPivot;
    public float openAngle = 90f;
    public float openSpeed = 120f;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    private bool isOpen;
    private bool isOpening;

    void Start()
    {
        if (doorPivot == null)
        {
            Debug.LogError("Door Pivot не назначен!", this);
            enabled = false;
            return;
        }

        closedRotation = doorPivot.localRotation;

        openRotation = closedRotation *
                       Quaternion.Euler(0f, openAngle, 0f);
    }

    void Update()
    {
        if (!isOpening)
            return;

        doorPivot.localRotation = Quaternion.RotateTowards(
            doorPivot.localRotation,
            openRotation,
            openSpeed * Time.deltaTime
        );

        if (Quaternion.Angle(
            doorPivot.localRotation,
            openRotation) < 0.1f)
        {
            doorPivot.localRotation = openRotation;
            isOpening = false;
        }
    }

    public override void Interact(PlayerInteraction player)
    {
        if (isOpen)
            return;

        if (player.HasSpecificKey(requiredKeyID))
        {
            isOpen = true;
            isOpening = true;

            player.UseKey();

            Debug.Log("Дверь открывается!");
        }
        else
        {
            Debug.Log("Нужен другой ключ!");
        }
    }
}
