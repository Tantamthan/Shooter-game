using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.Audio;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class MenuManager : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject settingsPanel;

    [Header("Settings Components")]
    public AudioMixer audioMixer;
    public TMP_Dropdown resolutionDropdown;
    Resolution[] resolutions;

    [Header("UI Elements To Load")]
    public Slider volumeSlider;
    public Toggle fullscreenToggle;
    public TMP_Dropdown qualityDropdown;

    [Header("Audio References")]
    private AudioSource masterAudioSource;
    public AudioClip uiClickSound;

    [Header("Mute Settings")]
    public Toggle muteToggle;
    public Image muteIconImage;
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;

    [System.Obsolete]
    void Start()
    {
        masterAudioSource = GetComponent<AudioSource>();

        // --- BẮT ĐẦU ĐOẠN CODE SỬA ĐỔI LỌC 60HZ ---

        // 1. Lấy tất cả độ phân giải hệ thống hỗ trợ
        Resolution[] allResolutions = Screen.resolutions;

        // 2. Tạo danh sách tạm để chứa các độ phân giải 60Hz
        List<Resolution> filteredResolutions = new List<Resolution>();

        for (int i = 0; i < allResolutions.Length; i++)
        {
            // Kiểm tra nếu tần số quét (refreshRate) bằng 60
            if (allResolutions[i].refreshRate == 60)
            {
                filteredResolutions.Add(allResolutions[i]);
            }
        }

        // 3. Gán danh sách đã lọc vào biến toàn cục 'resolutions'
        // Để các hàm khác (như SetResolution) sử dụng đúng danh sách này
        resolutions = filteredResolutions.ToArray();

        // --- KẾT THÚC ĐOẠN CODE SỬA ĐỔI ---

        resolutionDropdown.ClearOptions();
        List<string> options = new List<string>();
        int currentResolutionIndex = 0;

        for (int i = 0; i < resolutions.Length; i++)
        {
            // Hiển thị thêm Hz vào tên cho dễ nhìn (VD: 1920 x 1080 @ 60Hz)
            string option = resolutions[i].width + " x " + resolutions[i].height + " @ " + resolutions[i].refreshRate + "Hz";
            options.Add(option);

            if (resolutions[i].width == Screen.currentResolution.width &&
                resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }
        resolutionDropdown.AddOptions(options);


        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        volumeSlider.value = savedVolume;
        SetVolume(savedVolume);

        // 2. Load Quality
        int savedQuality = PlayerPrefs.GetInt("QualityLevel", 3);
        qualityDropdown.value = savedQuality;
        SetQuality(savedQuality);

        // 3. Load Fullscreen
        bool savedFullscreen = PlayerPrefs.GetInt("IsFullscreen", 1) == 1;
        fullscreenToggle.isOn = savedFullscreen;
        SetFullscreen(savedFullscreen);

        // 4. Load Resolution Index
        int savedResIndex = PlayerPrefs.GetInt("ResolutionIndex", currentResolutionIndex);

        // Kiểm tra an toàn để tránh lỗi IndexOutOfRange nếu danh sách mới ngắn hơn danh sách cũ đã lưu
        if (savedResIndex >= resolutions.Length) savedResIndex = 0;

        resolutionDropdown.value = savedResIndex;
        resolutionDropdown.RefreshShownValue();

        if (muteToggle != null)
        {
            bool isMuted = PlayerPrefs.GetInt("IsMuted", 0) == 1;
            muteToggle.isOn = isMuted;
            UpdateMuteIcon(isMuted);
            SetMute(isMuted);
        }
    }


    public void StartGame()
    {

        StartCoroutine(StartGameCoroutine());
    }

    private IEnumerator StartGameCoroutine()
    {

        if (masterAudioSource != null && uiClickSound != null)
        {
            masterAudioSource.PlayOneShot(uiClickSound);

            yield return new WaitForSeconds(0.3f);
        }


        SceneManager.LoadScene("Character");
    }


    public void QuitGame()
    {
        StartCoroutine(QuitGameCoroutine());
    }

    private IEnumerator QuitGameCoroutine()
    {

        if (masterAudioSource != null && uiClickSound != null)
        {
            masterAudioSource.PlayOneShot(uiClickSound);

            yield return new WaitForSeconds(0.3f);
        }


        Application.Quit();
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
        {

            if (masterAudioSource != null && uiClickSound != null)
            {
                masterAudioSource.PlayOneShot(uiClickSound);
            }

            settingsPanel.SetActive(true);
        }
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
        {

            if (masterAudioSource != null && uiClickSound != null)
            {
                masterAudioSource.PlayOneShot(uiClickSound);
            }

            settingsPanel.SetActive(false);
        }
    }

    public void SetVolume(float volume)
    {
        // SỬA LỖI: Kiểm tra nếu volume chạm đáy (<= 0 hoặc rất nhỏ)
        // 0.0001f là ngưỡng an toàn để tránh lỗi số học
        if (volume <= 0.0001f)
        {
            // Gán cứng -80dB để tắt tiếng hoàn toàn
            audioMixer.SetFloat("MasterVolume", -80f);
        }
        else
        {
            // Chỉ tính logarit khi volume > 0
            audioMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20);
        }

        PlayerPrefs.SetFloat("MasterVolume", volume);
    }

    public void SetResolution(int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
        PlayerPrefs.SetInt("ResolutionIndex", resolutionIndex);
    }

    public void SetQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
        PlayerPrefs.SetInt("QualityLevel", qualityIndex);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("IsFullscreen", isFullscreen ? 1 : 0);
    }
    public void SetMute(bool isMuted)
    {
        if (isMuted)
        {
            audioMixer.SetFloat("MasterVolume", -80f);
        }
        else
        {
            SetVolume(volumeSlider.value);
        }

        // Lưu trạng thái
        PlayerPrefs.SetInt("IsMuted", isMuted ? 1 : 0);

        UpdateMuteIcon(isMuted);
    }


    void UpdateMuteIcon(bool isMuted)
    {
        if (muteIconImage != null)
        {

            muteIconImage.sprite = isMuted ? soundOffSprite : soundOnSprite;
        }
    }
}