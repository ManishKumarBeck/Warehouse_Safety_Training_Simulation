using UnityEngine;
using System.Collections.Generic;

public class WarehouseManager : MonoBehaviour
{
    [Header("Task Config")]
    [SerializeField] private List<InspectableItemData> itemsToCollect = new List<InspectableItemData>();

    [Header("Spawning")]
    [SerializeField] private List<Transform> spawnPoints = new List<Transform>();

    [Header("Scene References")]
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject quizPanel;
    
    [Header("Avatar Guide")]
    public AvatarGuide avatar; 
    public AudioClip introInstruction;
    public AudioClip firstItemInstruction;
    public AudioClip secondItemInstruction;
    public AudioClip thirdItemInstruction;
    public AudioClip finalItemInstruction;

    private int _itemsCollected;
    private readonly HashSet<string> _collectedItemNames = new HashSet<string>();

    void OnEnable()
    {
        ItemCollectionZone.OnItemDroppedInZone += HandleItemCollected;
    }

    void OnDisable()
    {
        ItemCollectionZone.OnItemDroppedInZone -= HandleItemCollected;
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        if (quizPanel == null)
        {
            Debug.LogError($"[{nameof(WarehouseManager)}] Quiz panel not assigned.");
            return;
        }

        quizPanel.SetActive(false);
        SpawnItems();
        
        if (avatar != null && introInstruction != null)
        {
            if (avatar.isActiveAndEnabled == false)
            {
                avatar.enabled = true;
            }
            avatar.PlayInstruction(introInstruction);
        }
    }

    private void SpawnItems()
    {
        if (itemsToCollect == null || itemsToCollect.Count == 0)
        {
            Debug.LogWarning($"[{nameof(WarehouseManager)}] No items to collect assigned.");
            return;
        }

        if (spawnPoints == null || spawnPoints.Count == 0)
        {
            Debug.LogWarning($"[{nameof(WarehouseManager)}] No spawn points assigned.");
            return;
        }

        var availableSpawns = new List<Transform>(spawnPoints);

        foreach (var itemData in itemsToCollect)
        {
            if (itemData == null || itemData.itemPrefab == null)
            {
                Debug.LogWarning($"[{nameof(WarehouseManager)}] Skipping invalid item data.");
                continue;
            }

            if (availableSpawns.Count == 0)
            {
                Debug.LogWarning($"[{nameof(WarehouseManager)}] Not enough spawn points for all items.");
                break;
            }

            int index = Random.Range(0, availableSpawns.Count);
            Transform spawnPoint = availableSpawns[index];
            availableSpawns.RemoveAt(index);

            GameObject itemGO = Instantiate(itemData.itemPrefab, spawnPoint.position, spawnPoint.rotation);
            
            itemGO.transform.localScale *= 0.3f;

            var grabbable = itemGO.GetComponent<GrabbableItem>();
            if (grabbable == null)
            {
                grabbable = itemGO.AddComponent<GrabbableItem>();
            }

            // Assign name safely through the encapsulated property
            var nameField = typeof(GrabbableItem).GetField("itemName", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (nameField != null)
            {
                nameField.SetValue(grabbable, itemData.itemName);
            }
        }
    }

    private void HandleItemCollected(string itemName)
    {
        if (string.IsNullOrEmpty(itemName))
        {
            Debug.LogWarning($"[{nameof(WarehouseManager)}] Received empty item name.");
            return;
        }

        if (_collectedItemNames.Contains(itemName)) return;

        _collectedItemNames.Add(itemName);
        _itemsCollected++;
        ProgressManager.Instance?.MarkStepComplete();
        Debug.Log($"Collected: {itemName}. Total: {_itemsCollected}");
        
        if (_itemsCollected == 1 && avatar != null && firstItemInstruction != null)
        {
            // This is the first item
            avatar.PlayInstruction(firstItemInstruction);
        }

        if (_itemsCollected == 2 && avatar != null && finalItemInstruction != null)
        {
            avatar.PlayInstruction(secondItemInstruction);
        }

        if (_itemsCollected == 3 && avatar != null && thirdItemInstruction != null)
        {
            avatar.PlayInstruction(thirdItemInstruction);
        }

        if (_itemsCollected >= itemsToCollect.Count)
        {
            // This is the final item
            if (avatar != null && finalItemInstruction != null)
            {
                avatar.PlayInstruction(finalItemInstruction);
            }
            
            CompleteTask();
        }
    }

    private void CompleteTask()
    {
        if (player != null)
            player.SetActive(false);
        else
            Debug.LogWarning($"[{nameof(WarehouseManager)}] Player reference not set.");

        var timer = GetComponent<WarehouseTimerUI>();
        if (timer != null)
            timer.enabled = false;

        if (GameManager.Instance != null)
            GameManager.Instance.CompleteWarehouseTask();
        else
            Debug.LogWarning($"[{nameof(WarehouseManager)}] GameManager instance not found.");

        quizPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
    }
    
    public void QuitApplication()
    {
        Application.Quit();
    }
}
