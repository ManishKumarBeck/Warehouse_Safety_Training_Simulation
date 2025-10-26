using UnityEngine;

public class PlayerGrab : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform itemHolder; // Empty object in front of the camera

    [Header("Config")]
    [SerializeField] private float grabDistance = 3f;
    [SerializeField] private KeyCode grabKey = KeyCode.E;

    private GrabbableItem _heldItem;

    void Update()
    {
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

    private void TryGrab()
    {
        if (playerCamera == null || itemHolder == null)
        {
            Debug.LogError($"[{nameof(PlayerGrab)}] Missing playerCamera or itemHolder reference.");
            return;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, grabDistance))
        {
            var item = hit.collider.GetComponent<GrabbableItem>();
            if (item == null) return;

            _heldItem = item;
            _heldItem.Grab(itemHolder);
        }
    }

    private void DropItem()
    {
        if (_heldItem == null) return;

        _heldItem.Drop();
        _heldItem = null;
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