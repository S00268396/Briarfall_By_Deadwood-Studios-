using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// Represents a single UI inventory slot and manages its item icon display.
public class Slot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI Components")]
    public Image iconDisplay;

    [HideInInspector] public int slotIndex;
    [HideInInspector] public bool isHovering;

    void Awake()
    {
        // Auto-resolve the child "Icon" Image once at startup if not manually assigned
        if (iconDisplay == null)
            iconDisplay = transform.Find("Icon")?.GetComponent<Image>();

        if (iconDisplay == null)
            Debug.LogWarning($"{name} has no child called 'Icon' with an Image component!", this);
    }

    public void OnPointerEnter(PointerEventData eventData) => isHovering = true;
    public void OnPointerExit(PointerEventData eventData) => isHovering = false;

    /// Updates the slot's sprite, or hides the icon if the item/sprite is null.
    public void UpdateSlot(InventoryItem item)
    {
        if (iconDisplay == null) return;

        Sprite sprite = item?.Item?.Icon;
        iconDisplay.sprite = sprite;
        iconDisplay.enabled = sprite != null;
    }

    /// Clears the slot's visual icon.
    public void ClearSlot() => UpdateSlot(null);
}