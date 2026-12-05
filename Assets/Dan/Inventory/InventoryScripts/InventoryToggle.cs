using UnityEngine;

/// Toggles the inventory UI panel, cursor lock state, and player movement/camera controls.
public class InventoryToggle : MonoBehaviour
{
    public GameObject inventoryPanel; // Drag your inventory panel here

    [Header("Player Scripts to Pause While Open")]
    public MonoBehaviour playerLook;
    public MonoBehaviour playerToolHandler;
    public MonoBehaviour playerMovement;

    private InventoryDragHandler dragHandler;
    private bool isOpen = false;

    void Start()
    {
        // Ensure inventory starts closed
        inventoryPanel?.SetActive(false);

        // Cache the drag handler once at startup instead of searching for it in Update()
        dragHandler = FindFirstObjectByType<InventoryDragHandler>();

        // Auto-find player scripts on the Player object if not assigned in the Inspector
        PlayerToolHandler handler = FindFirstObjectByType<PlayerToolHandler>();
        if (handler != null)
        {
            GameObject player = handler.gameObject;
            playerLook ??= player.GetComponent("PlayerLook") as MonoBehaviour;
            playerToolHandler ??= handler;
            playerMovement ??= player.GetComponent("PlayerMovement") as MonoBehaviour;
        }
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.I)) return;

        isOpen = !isOpen;
        inventoryPanel?.SetActive(isOpen);

        // Unlock and show the mouse cursor when the inventory is open
        Cursor.visible = isOpen;
        Cursor.lockState = isOpen ? CursorLockMode.None : CursorLockMode.Locked;

        // Pause camera look, tool usage, and movement while inventory is open
        if (playerLook != null) playerLook.enabled = !isOpen;
        if (playerToolHandler != null) playerToolHandler.enabled = !isOpen;
        if (playerMovement != null) playerMovement.enabled = !isOpen;

        // Cancel any unfinished item drag when closing the inventory
        if (!isOpen)
            dragHandler?.CancelDrag();
    }
}