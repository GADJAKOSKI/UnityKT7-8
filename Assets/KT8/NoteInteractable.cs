
using UnityEngine;

public class NoteInteractable : InteractableObject
{
    [Header("Note Content")]
    public string noteTitle = "Записка";

    [TextArea(5, 15)]
    public string noteText = "Текст записки...";

    public bool IsOpen { get; private set; }

    public override void Interact(PlayerInteraction player)
    {
        player.OpenNote(this);
    }

    public void ShowNote()
    {
        IsOpen = true;
    }

    public void CloseNote()
    {
        IsOpen = false;
    }
}
