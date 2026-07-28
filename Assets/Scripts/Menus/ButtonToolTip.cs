using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonToolTip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private string tooltipText;
    [SerializeField] private TextMeshProUGUI text;

    public void OnPointerEnter(PointerEventData eventData)
    {
        text.text = tooltipText;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        text.text = "";
    }
}
