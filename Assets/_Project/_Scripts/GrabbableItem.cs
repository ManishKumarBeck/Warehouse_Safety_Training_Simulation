using UnityEngine;

[RequireComponent(typeof(Collider))]
public class GrabbableItem : MonoBehaviour
{
    [SerializeField] private string itemName;
    private Rigidbody _rb;

    public string ItemName => itemName;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        if (_rb == null)
        {
            _rb = gameObject.AddComponent<Rigidbody>();
            _rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }

        _rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    public void Grab(Transform newParent)
    {
        if (newParent == null)
        {
            Debug.LogWarning($"[{nameof(GrabbableItem)}] Tried to grab {name} with a null parent.");
            return;
        }

        _rb.isKinematic = true;
        //_rb.isKinematic = false;
        _rb.detectCollisions = false;
        transform.SetParent(newParent, true);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void Drop()
    {
        _rb.isKinematic = false;
        _rb.detectCollisions = true;
        transform.SetParent(null, true);
    }
}