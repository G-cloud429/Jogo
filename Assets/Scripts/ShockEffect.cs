
using UnityEngine;
using System.Collections;

public class ShockEffect : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private bool isShocked = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void TakeShock()
    {
        if (!isShocked)
            StartCoroutine(FlashEffect());
    }

    IEnumerator FlashEffect()
    {
        isShocked = true;

        for (int i = 0; i < 6; i++)
        {
            spriteRenderer.enabled = false;
            yield return new WaitForSeconds(0.1f);

            spriteRenderer.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }

        isShocked = false;
    }
}
