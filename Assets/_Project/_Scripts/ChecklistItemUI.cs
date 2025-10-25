using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChecklistItemUI : MonoBehaviour
{
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI statusText;

    public void SetStatus(string status, Color color)
    {
        if (statusText == null)
        {
            Debug.LogWarning($"{nameof(ChecklistItemUI)}: Status Text reference is missing.");
            return;
        }

        statusText.text = status;
        statusText.color = color;
    }

    public void SetItemName(string name)
    {
        if (itemNameText == null)
        {
            Debug.LogWarning($"{nameof(ChecklistItemUI)}: Item Name Text reference is missing.");
            return;
        }

        itemNameText.text = name;
    }
}