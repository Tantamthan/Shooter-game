using System.Collections;
using UnityEngine;

public class FlashEffect : MonoBehaviour
{
    [Header("Cấu hình")]
    public float flashDuration = 0.1f; // Thời gian nháy 
    public Color flashColor = Color.red; // Màu khi bị đánh

    private SpriteRenderer spriteRenderer;
    private Color originalColor; // Lưu màu gốc để trả lại
    private Coroutine flashRoutine;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        // Lưu lại màu gốc 
        originalColor = spriteRenderer.color;
    }


    public void Flash()
    {
        // Nếu đang nháy dở thì dừng lại để nháy cái mới 
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {

        spriteRenderer.color = flashColor;

      
        yield return new WaitForSeconds(flashDuration);

      
        spriteRenderer.color = originalColor;

        flashRoutine = null;
    }
}