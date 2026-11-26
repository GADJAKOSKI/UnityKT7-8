
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Camera")]
    public Camera playerCamera;

    [Header("Interaction")]
    public float interactionDistance = 3f;
    public Transform itemHolder;

    [Header("Interaction Hint")]
    public bool showInteractionHint = true;

    [TextArea(1, 3)]
    public string interactionHintText = "E — взаимодействовать";

    public float hintOffsetY = 100f;

    [Header("Note Appearance")]
    public Color noteBackgroundColor = new Color(0f, 0f, 0f, 0.75f);
    public Color noteTextColor = Color.white;
    public int noteTitleFontSize = 30;
    public int noteBodyFontSize = 20;

    private bool canShowHint;

    private KeyInteractable heldKey;
    private NoteInteractable openedNote;

    private PlayerController playerController;

    void Start()
    {
        playerController = GetComponent<PlayerController>();

        if (playerController == null)
        {
            Debug.LogWarning(
                "PlayerInteraction: PlayerController не найден на этом объекте."
            );
        }

        if (itemHolder == null)
        {
            Debug.LogWarning(
                "PlayerInteraction: Item Holder не назначен!"
            );
        }
    }

    void Update()
    {
        if (openedNote != null)
        {
            canShowHint = false;

            if (Keyboard.current != null &&
                (Keyboard.current.eKey.wasPressedThisFrame ||
                 Keyboard.current.escapeKey.wasPressedThisFrame))
            {
                CloseNote();
            }

            return;
        }

        CheckForInteractable();

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            TryInteract();
        }
    }

    void CheckForInteractable()
    {
        canShowHint = false;

        if (playerCamera == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            InteractableObject interactable =
                hit.collider.GetComponentInParent<InteractableObject>();

            if (interactable != null)
                canShowHint = true;
        }
    }

    void TryInteract()
    {
        if (playerCamera == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            InteractableObject interactable =
                hit.collider.GetComponentInParent<InteractableObject>();

            if (interactable != null)
                interactable.Interact(this);
        }
    }

    public void TryPickupKey(KeyInteractable key)
    {
        if (key == null || itemHolder == null)
            return;

        if (heldKey != null)
            return;

        heldKey = key;

        key.Pickup(itemHolder);
    }

    public bool HasSpecificKey(string keyID)
    {
        return heldKey != null && heldKey.keyID == keyID;
    }

    public void UseKey()
    {
        if (heldKey == null)
            return;

        Destroy(heldKey.gameObject);

        heldKey = null;
    }

    public void OpenNote(NoteInteractable note)
    {
        if (note == null)
            return;

        openedNote = note;
        openedNote.ShowNote();

        canShowHint = false;

        if (playerController != null)
            playerController.SetControlEnabled(false);
    }

    public void CloseNote()
    {
        if (openedNote != null)
        {
            openedNote.CloseNote();
            openedNote = null;
        }

        if (playerController != null)
            playerController.SetControlEnabled(true);

        canShowHint = false;
    }

    void OnGUI()
    {
        if (openedNote != null)
        {
            DrawNote();
            return;
        }

        if (showInteractionHint && canShowHint)
            DrawInteractionHint();
    }

    void DrawNote()
    {
        GUI.color = noteBackgroundColor;

        GUI.DrawTexture(
            new Rect(0, 0, Screen.width, Screen.height),
            Texture2D.whiteTexture
        );

        GUI.color = Color.white;

        float panelWidth = Screen.width * 0.65f;
        float panelHeight = Screen.height * 0.65f;

        float panelX = (Screen.width - panelWidth) / 2f;
        float panelY = (Screen.height - panelHeight) / 2f;

        GUIStyle titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = noteTitleFontSize;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = noteTextColor;
        titleStyle.wordWrap = true;

        GUIStyle bodyStyle = new GUIStyle(GUI.skin.label);
        bodyStyle.fontSize = noteBodyFontSize;
        bodyStyle.alignment = TextAnchor.UpperLeft;
        bodyStyle.normal.textColor = noteTextColor;
        bodyStyle.wordWrap = true;

        GUI.Label(
            new Rect(panelX, panelY, panelWidth, 60),
            openedNote.noteTitle,
            titleStyle
        );

        GUI.Label(
            new Rect(
                panelX + 20,
                panelY + 80,
                panelWidth - 40,
                panelHeight - 130
            ),
            openedNote.noteText,
            bodyStyle
        );

        GUIStyle closeStyle = new GUIStyle(GUI.skin.label);
        closeStyle.fontSize = 16;
        closeStyle.alignment = TextAnchor.MiddleCenter;
        closeStyle.normal.textColor = Color.white;

        GUI.Label(
            new Rect(
                panelX,
                panelY + panelHeight - 40,
                panelWidth,
                30
            ),
            "E / Escape — закрыть",
            closeStyle
        );
    }

    void DrawInteractionHint()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);

        style.fontSize = 20;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = Color.white;

        float width = 400f;
        float height = 40f;

        GUI.Label(
            new Rect(
                (Screen.width - width) / 2f,
                Screen.height - hintOffsetY,
                width,
                height
            ),
            interactionHintText,
            style
        );
    }
}
