
using UnityEngine;
using UnityEngine.EventSystems;

public class TrashBin : MonoBehaviour, IDropHandler
{
    public string acceptedTrash;

    public void OnDrop(PointerEventData eventData)
    {
        DraggableTrash trash = eventData.pointerDrag
            .GetComponent<DraggableTrash>();

        if (trash != null && trash.trashType == acceptedTrash)
        {
            Destroy(trash.gameObject);
            Debug.Log("Resíduo colocado corretamente!");
        }
        else
        {
            Debug.Log("Contentor errado!");
        }
    }
}
