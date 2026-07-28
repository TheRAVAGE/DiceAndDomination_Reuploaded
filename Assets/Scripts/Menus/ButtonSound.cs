using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonSound : MonoBehaviour, IPointerEnterHandler
{
    private Button button;

    void Start()
    {
        button = GetComponent<Button>();

        button.onClick.AddListener(() => {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonClickSound();
            }
        });
    }

    public void OnPointerEnter(PointerEventData eventData)
    {

        if (AudioManager.Instance != null && button.interactable)
        {
            AudioManager.Instance.PlayButtonHoverSound();
        }
    }
}
