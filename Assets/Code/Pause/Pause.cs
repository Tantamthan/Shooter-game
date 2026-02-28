using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;

public class Pause : MonoBehaviour
{
    [Header("UI References")]
    public Canvas canvas;
    public GameObject settingsPanel;

    [Header("Stats Panel")]
    public GameObject slotPrefab;
    public Transform panelContent;

    [Header("Settings Components")]
    public AudioMixer audioMixer;
    public Slider volumeSlider;
    public TMP_Dropdown resolutionDropdown;
    public Toggle fullscreenToggle;
    public TMP_Dropdown qualityDropdown;

    [Header("Mute Settings")] // <--- THÊM MỚI
    public Toggle muteToggle;
    public Image muteIconImage;
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;

    private bool isPause = false;
    private Dictionary<string, Sprite> iconDict;
    private Resolution[] resolutions;

    void Start()
    {
        if (canvas != null)
        {
            canvas.sortingOrder = 100;
            canvas.gameObject.SetActive(false);
        }

        if (settingsPanel != null) settingsPanel.SetActive(false);

        // 2. Load Icons Stats
        iconDict = new Dictionary<string, Sprite>
        {
            {"MaxHP", Resources.Load<Sprite>("Pause/max_hp")},
            {"Armor", Resources.Load<Sprite>("Pause/armor")},
            {"HealPerHit", Resources.Load<Sprite>("Pause/hp_regeneration")},
            {"Dodge", Resources.Load<Sprite>("Pause/dodge")},
            {"MoveSpeed", Resources.Load<Sprite>("Pause/speed")},
            {"MeleeDamage", Resources.Load<Sprite>("Pause/melee_damage")},
            {"RangedDamage", Resources.Load<Sprite>("Pause/ranged_damage")},
            {"AttackSpeed", Resources.Load<Sprite>("Pause/attack_speed")},
            {"DamageMultiplier", Resources.Load<Sprite>("Pause/percent_damage")},
            {"CriticalChance", Resources.Load<Sprite>("Pause/crit_chance")},
            {"Range", Resources.Load<Sprite>("Pause/range")},
        };

        SetupSettings();
    }

    void SetupSettings()
    {
        // 1. Setup Resolution
        if (resolutionDropdown != null)
        {
            resolutions = Screen.resolutions;
            resolutionDropdown.ClearOptions();
            List<string> options = new List<string>();
            int currentResolutionIndex = 0;

            for (int i = 0; i < resolutions.Length; i++)
            {
                string option = resolutions[i].width + " x " + resolutions[i].height;
                options.Add(option);

                if (resolutions[i].width == Screen.currentResolution.width &&
                    resolutions[i].height == Screen.currentResolution.height)
                {
                    currentResolutionIndex = i;
                }
            }
            resolutionDropdown.AddOptions(options);

            int savedResIndex = PlayerPrefs.GetInt("ResolutionIndex", currentResolutionIndex);
            resolutionDropdown.value = savedResIndex;
            resolutionDropdown.RefreshShownValue();
        }

        // 2. Load Settings khác
        if (volumeSlider != null) volumeSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
        if (qualityDropdown != null) qualityDropdown.value = PlayerPrefs.GetInt("QualityLevel", 3);
        if (fullscreenToggle != null) fullscreenToggle.isOn = PlayerPrefs.GetInt("IsFullscreen", 1) == 1;

        // 3. Setup Mute Toggle & Icon
        if (muteToggle != null)
        {
            // Lấy trạng thái đã lưu
            bool savedMuteState = PlayerPrefs.GetInt("IsMuted", 0) == 1;

            muteToggle.isOn = savedMuteState;

            // Cập nhật Icon ngay lập tức khi mở menu
            UpdateMuteIcon(savedMuteState);

            // Áp dụng âm thanh
            SetMute(savedMuteState);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (settingsPanel != null && settingsPanel.activeSelf)
            {
                CloseSettings();
            }
            else
            {
                getPause();
            }
        }
    }

    public void getPause()
    {
        isPause = !isPause;

        if (canvas != null) canvas.gameObject.SetActive(isPause);

        Time.timeScale = isPause ? 0f : 1f;

        if (isPause)
        {
            if (canvas != null) canvas.gameObject.SetActive(true);
            if (settingsPanel != null) settingsPanel.SetActive(false);
            UpdatePauseStats();
        }
    }


    public void OpenSettings()
    {
        if (canvas != null) canvas.gameObject.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (canvas != null) canvas.gameObject.SetActive(true);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("New");
    }


    public void SetVolume(float volume)
    {
        if (audioMixer != null)
            audioMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }

    public void SetResolution(int resolutionIndex)
    {
        if (resolutions == null || resolutionIndex >= resolutions.Length) return;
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
            if (audioMixer != null) audioMixer.SetFloat("MasterVolume", -80f);
        }
        else
        {
            if (volumeSlider != null) SetVolume(volumeSlider.value);
        }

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

    void UpdatePauseStats()
    {

        if (PlayerStats.Instance == null) return;
        foreach (Transform child in panelContent) Destroy(child.gameObject);

        (string displayName, float value, string iconKey)[] stats =
        {
            ("MaxHP", PlayerStats.Instance.maxHP, "MaxHP"),
            ("Armor", PlayerStats.Instance.Armor, "Armor"),
            ("HealPerHit", PlayerStats.Instance.healPerHit, "HealPerHit"),
            ("Dodge", PlayerStats.Instance.dodgeChance, "Dodge"),
            ("MoveSpeed", PlayerStats.Instance.moveSpeed, "MoveSpeed"),
            ("MeleeDamage", PlayerStats.Instance.meleeDamage, "MeleeDamage"),
            ("RangedDamage", PlayerStats.Instance.rangedDamage, "RangedDamage"),
            ("AttackSpeed", PlayerStats.Instance.attackSpeed, "AttackSpeed"),
            ("%Damage", PlayerStats.Instance.dameMultiplier, "DamageMultiplier"),
            ("CriticalChance", PlayerStats.Instance.criticalChance, "CriticalChance"),
            ("Range", PlayerStats.Instance.Range, "Range")
        };

        foreach (var stat in stats)
        {
            if (slotPrefab == null) continue;
            GameObject slot = Instantiate(slotPrefab, panelContent);
            slot.transform.localScale = Vector3.one;
            slot.transform.localPosition = Vector3.zero;

            Transform iconTr = slot.transform.Find("Icon");
            Transform textTr = slot.transform.Find("Text");

            if (iconTr != null)
            {
                Image iconImage = iconTr.GetComponent<Image>();
                if (iconImage != null && iconDict.ContainsKey(stat.iconKey))
                    iconImage.sprite = iconDict[stat.iconKey];
            }
            if (textTr != null)
            {
                TMP_Text valueText = textTr.GetComponent<TMP_Text>();
                if (valueText != null) valueText.text = stat.displayName + ": " + stat.value;
            }
        }
    }
}