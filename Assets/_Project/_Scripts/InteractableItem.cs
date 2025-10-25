using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections.Generic;

[RequireComponent(typeof(Collider))]
public class InteractableItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    [Header("Data")]
    public InspectableItemData itemData;

    [Header("Visuals")]
    public Material glowMaterial;

    public static event System.Action<InteractableItem> OnItemSelected;
    public static event System.Action<AudioClip> OnItemHovered;

    private Material _originalMaterial;
    private Renderer _renderer;
    private bool _isSelected = false;
    private Renderer[] _childRenderers;
    private List<Material[]> _childMaterials = new List<Material[]>();

    void Awake()
    {
        _renderer = GetComponent<Renderer>();
        if (_renderer != null)
        {
            _originalMaterial = _renderer.material;
        }

        _childRenderers = GetComponentsInChildren<Renderer>();
        if (_childRenderers != null)
        {
            foreach (var childRenderer in _childRenderers)
            {
                _childMaterials.Add(childRenderer.materials);
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_isSelected) return;

        if (glowMaterial != null && _renderer != null)
        {
            _renderer.material = glowMaterial;
        }

        if (glowMaterial != null && _childRenderers != null)
        {
            for (int i = 0; i < _childRenderers.Length; i++)
            {
                _childRenderers[i].material = glowMaterial;
            }
        }

        if (itemData != null && itemData.narrationClip != null)
        {
            OnItemHovered?.Invoke(itemData.narrationClip);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (_isSelected) return;

        if (_renderer != null)
        {
            _renderer.material = _originalMaterial;
        }

        if (_childRenderers != null)
        {
            for (int i = 0; i < _childRenderers.Length; i++)
            {
                _childRenderers[i].materials = _childMaterials[i];
            }
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (_isSelected) return;

        OnItemSelected?.Invoke(this);
        SetSelected(true);
    }

    public void SetSelected(bool selected)
    {
        _isSelected = selected;

        if (_renderer != null)
        {
            _renderer.material = _originalMaterial;
        }

        if (_childRenderers != null)
        {
            for (int i = 0; i < _childRenderers.Length; i++)
            {
                _childRenderers[i].materials = _childMaterials[i];
            }
        }
    }
}
