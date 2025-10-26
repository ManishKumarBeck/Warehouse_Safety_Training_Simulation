using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ItemCollectionZone : MonoBehaviour
{
    public static event System.Action<string> OnItemDroppedInZone;

    void Awake()
    {
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            Debug.LogError($"[{nameof(ItemCollectionZone)}] No Collider found on {name}.");
            return;
        }

        col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other == null) return;

        var item = other.GetComponent<GrabbableItem>();
        if (item == null) return;

        // Notify listeners (e.g., WarehouseManager)
        OnItemDroppedInZone?.Invoke(item.ItemName);

        // Disable the item to mark it as collected
        item.gameObject.SetActive(false);
    }
}