using UnityEngine;
using UnityEngine.UI;

public class InspectionController : MonoBehaviour
{
    public static event System.Action OnInspectionClosed;
    
    [Header("Scene References")]
    [SerializeField] private Transform inspectionPoint;
    [SerializeField] private Button closeInspectionButton;
    [SerializeField] private ChecklistManager checklistManager;
    [SerializeField] private GameObject trayObjectsParent;

    private GameObject _currentItemInstance;
    private InteractableItem _currentItemData;

    private void Start()
    {
        InteractableItem.OnItemSelected += StartInspection;

        if (closeInspectionButton != null)
        {
            closeInspectionButton.onClick.AddListener(StopInspection);
            closeInspectionButton.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning($"{nameof(InspectionController)}: Close Inspection Button is not assigned.");
        }
    }

    private void OnDestroy()
    {
        InteractableItem.OnItemSelected -= StartInspection;

        if (closeInspectionButton != null)
            closeInspectionButton.onClick.RemoveListener(StopInspection);
    }

    private void StartInspection(InteractableItem item)
    {
        if (item == null || item.itemData == null || item.itemData.itemPrefab == null)
        {
            Debug.LogWarning($"{nameof(InspectionController)}: Invalid item or missing prefab.");
            return;
        }

        _currentItemData = item;

        if (trayObjectsParent != null)
            trayObjectsParent.SetActive(false);

        if (closeInspectionButton != null)
            closeInspectionButton.gameObject.SetActive(true);

        _currentItemInstance = Instantiate(item.itemData.itemPrefab, inspectionPoint.position, inspectionPoint.rotation);
        _currentItemInstance.transform.localScale *= 0.3f;
        _currentItemInstance.AddComponent<ObjectRotator>();
    }

    private void StopInspection()
    {
        OnInspectionClosed?.Invoke();
        if (checklistManager != null && _currentItemData != null && _currentItemData.itemData != null)
        {
            checklistManager.UpdateChecklistItem(_currentItemData.itemData.itemName);
        }

        if (_currentItemInstance != null)
        {
            Destroy(_currentItemInstance);
            _currentItemInstance = null;
        }

        _currentItemData = null;

        if (trayObjectsParent != null)
            trayObjectsParent.SetActive(true);

        if (closeInspectionButton != null)
            closeInspectionButton.gameObject.SetActive(false);
    }
}
