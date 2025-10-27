using UnityEngine;

[CreateAssetMenu(fileName = "NewInspectableItem", menuName = "Training/Inspectable Item")]
public class InspectableItemData : ScriptableObject
{
    [Header("Item Details")]
    public string itemName;
    [TextArea] public string itemDescription;

    [Header("Assets")]
    public GameObject itemPrefab; // The 3D model to inspect
    public AudioClip narrationClip; // The audio explanation 
}