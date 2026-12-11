
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableTrash : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public string trashType;

    private RectTransform rectTransform;
    private Canvas canvas;
    private Vector2 startPosition;
    private Image image;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        image = GetComponent<Image>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        startPosition = rectTransform.anchoredPosition;
        image.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition +=
            eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition = startPosition;
        image.raycastTarget = true;
    }
}
