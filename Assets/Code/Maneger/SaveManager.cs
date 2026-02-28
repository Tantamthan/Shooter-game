using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static WeaponManager;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    private string savePath;
    private const string SAVE_FILE_NAME = "savegame.json";
    public Button resume;
    private bool shouldApplyPendingData = false;
    private readonly List<PlayerStarsData> PlayerStarsDatas = new();
    private readonly List<WeaponData> weapondatas = new();
    // Đặt biến này là private để chỉ sử dụng nội bộ trong SaveManager, 
    // tránh các script khác tự ý truy cập/sửa đổi dữ liệu đang chờ tải.
    public GameData pendingGameData;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            savePath = Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME);
            Debug.Log($"Vị trí lưu file: {savePath}");
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }
    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "SampleScene" && pendingGameData != null && shouldApplyPendingData)
        {
            ApplyGameData(pendingGameData);

            shouldApplyPendingData = false;
        }
    }
    public void ResumeGame()
    {


        if (pendingGameData != null)
        {
            shouldApplyPendingData = true;
            SceneManager.LoadScene("SampleScene");
        }
        else
        {
            Debug.LogError("Lỗi: Không thể tải dữ liệu để tiếp tục.");
        }
    }

    public void Start()
    {
        pendingGameData = LoadGame();
        if (pendingGameData != null)
        {
            resume.gameObject.SetActive(true);
        }
    }
    // ⭐ BƯỚC 3: Hàm xử lý được gọi TỰ ĐỘNG sau khi Scene tải xong

    private void ApplyGameData(GameData dataToApply)
    {
        // Đảm bảo các Instance (Singleton) đã được khởi tạo trước khi truy cập
        if (PlayerStats.Instance == null || GameManager.Instance == null || PlayerAttack.Instance == null)
        {
            Debug.LogError("Lỗi Áp dụng Dữ liệu: Một hoặc nhiều Instance (PlayerStats, GameManager, PlayerAttack) chưa tồn tại.");
            return;
        }
        PlayerStats.Instance.currentExp = dataToApply.currentExp;

        GameManager.Instance.currentWave = dataToApply.currentWave;
        if (dataToApply.playerStars != null)
        {
            PlayerStarsDatas.AddRange(Resources.LoadAll<PlayerStarsData>("Characters"));
            foreach (PlayerStarsData s in PlayerStarsDatas)
            {
                if (s.name == dataToApply.playerStars)
                {

                    s.maxHP = dataToApply.maxHP;
                    s.Armor = dataToApply.currentArmor;
                    s.dodgeChance = dataToApply.dodgeChance;
                    s.moveSpeed = dataToApply.moveSpeed;
                    s.leves = dataToApply.currentLevel;

                    s.meleeDamage = dataToApply.meleeDamage;
                    s.rangedDamage = dataToApply.rangedDamage;
                    s.attackSpeed = dataToApply.attackSpeed;
                    s.dameMultiplier = dataToApply.dameMultiplier;
                    s.criticalChance = dataToApply.criticalChance;
                    s.Range = dataToApply.Range;
                    s.lifeSteal = dataToApply.lifeSteal;
                    s.healPerHit = dataToApply.healPerHit;
                    s.money = dataToApply.money;
                    GameManager.Instance.SelectedCharacter = s;
                    //PlayerStats.Instance.LoadIcon();
                    break;
                }
            }
        }
        if (dataToApply.equippedWeaponNames != null && PlayerAttack.Instance != null)
        {
            weapondatas.AddRange(Resources.LoadAll<WeaponData>("Weapon"));
            PlayerAttack.Instance.ClearAllWeapons();
            foreach (string nameweapon in dataToApply.equippedWeaponNames)
            {
                foreach (WeaponData s in weapondatas)
                {
                    if (s.name == nameweapon)
                    {
                        PlayerAttack.Instance.AddWeapon(s);
                        break;
                    }
                }
            }

        }
        Debug.Log("Dữ liệu Game đã được áp dụng thành công sau khi Scene tải.");
        pendingGameData = null;
    }

    // --- Giữ nguyên hàm SaveGame và LoadGame vì chúng đã chính xác ---

    public void SaveGame(GameData dataToSave)
    {
        try
        {
            string jsonString = JsonUtility.ToJson(dataToSave, true);
            File.WriteAllText(savePath, jsonString);
            PlayerPrefs.SetInt("HasSaveGame", 1);
            PlayerPrefs.Save();
            Debug.Log("LƯU GAME THÀNH CÔNG!");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Lỗi khi lưu game: {e.Message}");
        }
    }

    public GameData LoadGame()
    {
        if (!File.Exists(savePath))
        {
            Debug.LogWarning("Không tìm thấy file save. Tạo dữ liệu game mới.");
            return new GameData();
        }

        try
        {
            string jsonString = File.ReadAllText(savePath);
            GameData data = JsonUtility.FromJson<GameData>(jsonString);
            Debug.Log("TẢI GAME THÀNH CÔNG!");
            return data;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Lỗi khi tải game: {e.Message}");
            return new GameData();
        }
    }
}
