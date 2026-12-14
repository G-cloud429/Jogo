
using UnityEngine;
using UnityEngine.EventSystems;

public class TrashBin : MonoBehaviour, IDropHandler
{
    public string acceptedTrash;
    public AudioClip correctSound;

    public void OnDrop(PointerEventData eventData)
    {
        DraggableTrash trash = eventData.pointerDrag
            .GetComponent<DraggableTrash>();

        if (trash != null && trash.trashType == acceptedTrash)
        {
            if (correctSound != null)
            {
                AudioSource.PlayClipAtPoint(correctSound, Vector3.zero);
            }
            else
            {
                Debug.LogWarning("Não foi associado nenhum som!");
            }

            Destroy(trash.gameObject);
            Debug.Log("Resíduo colocado corretamente!");
        }
        else
        {
            Debug.Log("Contentor errado!");
        }
    }
}
