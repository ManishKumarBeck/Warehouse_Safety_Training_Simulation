using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ChecklistManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private List<InspectableItemData> itemsToInspect = new();

    [Header("UI References")]
    [SerializeField] private GameObject checklistItemPrefab;
    [SerializeField] private Transform checklistContainer;
    [SerializeField] private Button proceedButton;

    private readonly Dictionary<string, ChecklistItemUI> _checklistUI = new();
    private int _itemsCompleted;

    private void Start()
    {
        if (proceedButton == null)
        {
            Debug.LogWarning($"{nameof(ChecklistManager)}: Proceed button not assigned.");
            return;
        }

        proceedButton.interactable = false;

        if (GameManager.Instance != null)
            proceedButton.onClick.AddListener(GameManager.Instance.CompleteClassroom);
        else
            Debug.LogWarning($"{nameof(ChecklistManager)}: GameManager.Instance is null — cannot assign CompleteClassroom callback.");

        InitializeChecklist();
    }

    private void InitializeChecklist()
    {
        if (checklistItemPrefab == null || checklistContainer == null)
        {
            Debug.LogWarning($"{nameof(ChecklistManager)}: Missing checklist prefab or container.");
            return;
        }

        foreach (var item in itemsToInspect)
        {
            if (item == null || string.IsNullOrEmpty(item.itemName))
            {
                Debug.LogWarning($"{nameof(ChecklistManager)}: Skipping null or unnamed item.");
                continue;
            }

            if (_checklistUI.ContainsKey(item.itemName))
            {
                Debug.LogWarning($"{nameof(ChecklistManager)}: Duplicate item name '{item.itemName}' detected. Skipping duplicate.");
                continue;
            }

            var uiItem = Instantiate(checklistItemPrefab, checklistContainer);
            var uiScript = uiItem.GetComponent<ChecklistItemUI>();

            if (uiScript == null)
            {
                Debug.LogWarning($"{nameof(ChecklistManager)}: ChecklistItemUI component missing on prefab.");
                Destroy(uiItem);
                continue;
            }

            uiScript.itemNameText.text = item.itemName;
            uiScript.SetStatus("Pending", Color.yellow);
            _checklistUI.Add(item.itemName, uiScript);
        }
    }

    public void UpdateChecklistItem(string itemName)
    {
        if (string.IsNullOrEmpty(itemName))
        {
            Debug.LogWarning($"{nameof(ChecklistManager)}: Tried to update checklist with empty item name.");
            return;
        }

        if (!_checklistUI.TryGetValue(itemName, out var uiItem))
        {
            Debug.LogWarning($"{nameof(ChecklistManager)}: Item '{itemName}' not found in checklist.");
            return;
        }

        if (uiItem.statusText.text == "Pending")
        {
            uiItem.SetStatus("Inspection Completed", Color.green);
            _itemsCompleted++;
            ProgressManager.Instance?.MarkStepComplete();            
            CheckCompletion();
        }
    }

    private void CheckCompletion()
    {
        if (_itemsCompleted >= itemsToInspect.Count && proceedButton != null)
            proceedButton.interactable = true;
    }
}
