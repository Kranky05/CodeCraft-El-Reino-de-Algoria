using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonImageSwitcher : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Sprite idleImage;
    public Sprite hoverImage;

    private Image buttonImage;

    void Start()
    {
        buttonImage = GetComponent<Image>();
        buttonImage.sprite = idleImage; // Set default image
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        buttonImage.sprite = hoverImage; // Change to hover image
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        buttonImage.sprite = idleImage; // Change back to default image
    }
}
