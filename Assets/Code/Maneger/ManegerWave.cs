using System.Collections;
using System.Collections.Generic;
using TMPro;

using UnityEngine;
using UnityEngine.SceneManagement;


public class ManegerWave : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timetext;
    [SerializeField] TextMeshProUGUI waveText;

    public static ManegerWave instance; // Singleton của script này

    // ĐÃ XÓA: public static GameManager Instance; // KHÔNG được khai báo ở đây!

    [Header("UI Settings")]
    public GameObject victoryPanel; // Panel thắng cuộc (cần gán trong Inspector)

    bool waveRunning = true;
    public int currentWave = 1;
    int currentTime;

    // --- CÁC HÀM CƠ BẢN ---
    private void Awake()
    {
        // 1. TRIỂN KHAI SINGLETON AN TOÀN (chỉ trong Scene game)
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            // Nếu đã có một instance khác tồn tại, HỦY instance mới này.
            Destroy(gameObject);
            return;
        }

        // Cài đặt chất lượng (chỉ chạy một lần trong Awake)
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }

    public bool WaveRunning { get { return waveRunning; } }

    private void Start()
    {
        // Sử dụng GameManager.Instance (từ script GameManager chính)
        if (GameManager.Instance != null)
        {
            currentWave = GameManager.Instance.currentWave;
        }
        StartFirstWave();
    }

    // --- QUẢN LÝ WAVE VÀ THỜI GIAN ---
    private void StartFirstWave()
    {
        StopAllCoroutines();

        timetext.color = Color.white;
        waveRunning = true;
        currentTime = 2; // Thời gian khởi động

        waveText.text = "Wave: " + currentWave;
        StartCoroutine(WaveTime());

        // THAY ĐỔI: Không gọi StartSpawm() nữa, chỉ cần đảm bảo script được BẬT
        if (SpawmEntity.instance != null)
        {
            SpawmEntity.instance.enabled = true;
        }
    }

    IEnumerator WaveTime()
    {
        while (waveRunning && currentTime > 0)
        {
            yield return new WaitForSeconds(1f);
            currentTime--;

            timetext.text = currentTime.ToString();

            if (currentTime <= 0)
                WaveComplete();
        }
    }

    // Trong hàm StartNextWave()

    public void StartNextWave()
    {
        StopAllCoroutines();

        waveRunning = true;
        currentWave++;

        // Tăng thời gian cho các wave boss để đánh nhau lâu hơn
        if (currentWave == 10 || currentWave == 20)
        {
            currentTime = 60; // Cho 60 giây đánh Boss
        }
        else
        {
            currentTime = 30; // Wave thường 30 giây
        }

        Time.timeScale = 1f;

        waveText.text = "Wave: " + currentWave;
        timetext.color = Color.white;
        timetext.text = currentTime.ToString();

        StartCoroutine(WaveTime());

        if (SpawmEntity.instance != null)
        {
            SpawmEntity.instance.enabled = true; // Dòng này sẽ kích hoạt OnEnable bên kia để reset cờ Boss
                                                 // SpawmEntity.instance.StartSpawm(); // KHÔNG CẦN GỌI NỮA vì logic đã đưa vào Update bên kia
        }
    }

    // --- KẾT THÚC VÀ LƯU GAME ---
    private void WaveComplete()
    {
        StopAllCoroutines();
        waveRunning = false;

        timetext.text = "0";
        timetext.color = Color.green;

        if (SpawmEntity.instance != null)
        {
            SpawmEntity.instance.StopSpawm();
        }

        Time.timeScale = 0f; // Dừng game

        // --- XỬ LÝ LƯU GAME ---
        GameData gameData = new GameData();

        // Lưu data vào gameData... (Code này giữ nguyên)

        if (SaveManager.Instance != null)
        {
            // Giả định GameData đã được khởi tạo và gán giá trị đầy đủ
            SaveManager.Instance.SaveGame(gameData);
        }

        // Load Shop Scene đè lên game (Additive)
        SceneManager.LoadScene("ShopTest", LoadSceneMode.Additive);

    }

    // --- CHỨC NĂNG TĨNH (STATIC) ---
    // SỬA LỖI: Hàm tĩnh (static) phải truy cập các biến non-static qua 'instance'
    public static void Victory()
    {
        if (instance != null && instance.victoryPanel != null)
        {
            instance.victoryPanel.SetActive(true); // Hiện bảng
            Time.timeScale = 0f; // Dừng game
            Debug.Log("Game Over: VICTORY!");
        }
        else
        {
            Debug.LogWarning("ManegerWave: Chưa gắn Victory Panel hoặc Instance bị Null!");
        }
    }

    // --- CHUYỂN CẢNH ---
    // Hàm này nên được Button "Về Menu" gọi (dù Button nằm ở victoryPanel hay Shop Panel)
    public void GoToMainMenu()
    {
        // QUAN TRỌNG: Đảm bảo thời gian chạy lại trước khi load Scene
        Time.timeScale = 1f;

        // Dọn dẹp Scene Additive (nếu cần) trước khi Load Scene chính
        if (SceneManager.GetSceneByName("ShopTest").isLoaded)
        {
            SceneManager.UnloadSceneAsync("ShopTest");
        }

        // Tải Scene Menu chính (thay "New" bằng tên Scene Menu của bạn)
        SceneManager.LoadScene("New");
    }
}
