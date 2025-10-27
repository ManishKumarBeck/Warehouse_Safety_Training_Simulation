using UnityEngine;
using UnityEngine.UI;

public class PlayerGrab : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform itemHolder;

    [Header("Config")]
    [SerializeField] private float grabDistance = 3f;
    [SerializeField] private KeyCode grabKey = KeyCode.E;

    [Header("Crosshair Feedback")]
    [SerializeField] private Image crosshairImage;
    [SerializeField] private Color crosshairDefaultColor = Color.white;
    [SerializeField] private Color crosshairHighlightColor = Color.green;

    private GrabbableItem _heldItem;
    private GrabbableItem _itemInRange;

    private void Awake()
    {
        // Basic null checks to avoid runtime errors
        if (playerCamera == null)
            playerCamera = Camera.main;
        if (crosshairImage != null)
            crosshairImage.color = crosshairDefaultColor;
    }

    private void Update()
    {
        if (_heldItem == null)
        {
            CheckForGrabbable();
        }
        else if (_itemInRange != null)
        {
            _itemInRange = null;
            if (crosshairImage != null)
                crosshairImage.color = crosshairDefaultColor;
        }

        if (Input.GetKeyDown(grabKey))
        {
            if (_heldItem == null)
                TryGrab();
            else
                DropItem();
        }
        
        if (_heldItem != null)
        {
            
            FollowItem();
        }

    }

    private void CheckForGrabbable()
    {
        if (playerCamera == null)
            return;

        Ray ray = new(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, grabDistance))
        {
            GrabbableItem item = hit.collider.GetComponent<GrabbableItem>();
            if (item != null)
            {
                _itemInRange = item;
                if (crosshairImage != null)
                    crosshairImage.color = crosshairHighlightColor;
            }
            else
            {
                ClearCrosshair();
            }
        }
        else
        {
            ClearCrosshair();
        }
    }

    private void TryGrab()
    {
        if (_itemInRange == null)
            return;

        _heldItem = _itemInRange;
        _heldItem.Grab(itemHolder);
        _itemInRange = null;
    }

    private void DropItem()
    {
        if (_heldItem == null)
            return;

        _heldItem.Drop();
        _heldItem = null;
    }

    private void ClearCrosshair()
    {
        _itemInRange = null;
        if (crosshairImage != null)
            crosshairImage.color = crosshairDefaultColor;
    }
    private void FollowItem()
    {
        if (_heldItem == null) return;
        
        Vector3 targetPosition = itemHolder.position;
        Vector3 offset = _heldItem.transform.position - itemHolder.position; 

        // _heldItem.transform.position = Vector3.Lerp(_heldItem.transform.position, targetPosition + offset, Time.deltaTime * 10f); // Adjust speed
       
        _heldItem.transform.position = itemHolder.position;
    }

}
