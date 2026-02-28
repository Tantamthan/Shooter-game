using UnityEngine;
using TMPro; // Đảm bảo bạn đã import thư viện TextMeshPro

public class FPSCounter : MonoBehaviour
{
    public TMP_Text fpsText;

    public float pollingTime = 1f;

    private float timeAccumulator = 0f; 
    private int frameCount = 0;

    void Update()
    {
        timeAccumulator += Time.unscaledDeltaTime;

        frameCount++;

        if (timeAccumulator >= pollingTime)
        {
            float fps = frameCount / timeAccumulator;
            if (fpsText != null)
            {
                // Dùng RoundToInt để làm tròn số cho dễ đọc
                fpsText.text = Mathf.RoundToInt(fps).ToString() + " FPS";
            }

            // 5. Reset lại bộ đếm cho chu kỳ tiếp theo
            timeAccumulator = 0f;
            frameCount = 0;
        }
    }
}