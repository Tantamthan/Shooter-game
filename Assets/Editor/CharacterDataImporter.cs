// Đặt file này trong thư mục "Assets/Editor"
using UnityEngine;
using UnityEditor;
using System.Linq;

// Đảm bảo các lớp parsing JSON cũng được định nghĩa ở đây HOẶC nằm trong một file C# thông thường.
[System.Serializable]
public class CharacterStats // Tạo file CharacterStats.cs riêng để truy cập dễ hơn
{
    public string name;
    public float maxHP = 100f;
    public float Armor = 0f;
    public float dodgeChance = 0f;
    public float moveSpeed = 5f;
    public int leves = 1;
    public float meleeDamage = 10f;
    public float rangedDamage = 8f;
    public float attackSpeed = 1f;
    public float dameMultiplier = 0f;
    public float criticalChance = 0f;
    public float Range = 1f;
    public float lifeSteal = 0f;
    public float healPerHit = 0f;
    public float money = 0f;
}

[System.Serializable]
public class CharacterDatabase
{
    public CharacterStats[] characters;
}
// ----------------------------------------------------------------------


public class CharacterDataImporter : EditorWindow
{
    [MenuItem("Tools/Character Data/Import Stats from JSON")]
    public static void ShowWindow()
    {
        GetWindow<CharacterDataImporter>("JSON Importer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Công cụ nhập Stats Nhân vật từ JSON", EditorStyles.boldLabel);

        if (GUILayout.Button("Import & Gán Vĩnh Viễn Stats"))
        {
            ImportAndSaveStats();
        }

        EditorGUILayout.Space(10);
        EditorGUILayout.HelpBox("Chú ý: Thao tác này sẽ ghi đè dữ liệu Base Stats trong tất cả các ScriptableObject PlayerStarsData hiện có.", MessageType.Warning);
    }

    // 3. Logic chính để Load và Gán
    private static void ImportAndSaveStats()
    {
        // 3.1 Load và Parse JSON
        TextAsset jsonFile = Resources.Load<TextAsset>("Characters/Data"); // Load file Data (không cần .json)
        if (jsonFile == null)
        {
            Debug.LogError("Không tìm thấy file: Resources/Characters/Data. Đã bỏ qua Import.");
            return;
        }

        CharacterDatabase db = JsonUtility.FromJson<CharacterDatabase>(jsonFile.text);
        if (db?.characters == null || db.characters.Length == 0) return;

        // 3.2 Tìm tất cả ScriptableObject (SO) trong Project
        string[] guids = AssetDatabase.FindAssets("t:PlayerStarsData"); // "t:" là type
        bool anyChange = false;

        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            PlayerStarsData so = AssetDatabase.LoadAssetAtPath<PlayerStarsData>(assetPath);

            if (so == null) continue;

            string targetName = so.name.ToLower();
            // Tìm stats tương ứng trong JSON
            var stats = db.characters.FirstOrDefault(c =>c != null && c.name != null && c.name.ToLower() == targetName);
            if (stats != null)
            {
                so.maxHP = stats.maxHP;
                so.Armor = stats.Armor;
                so.dodgeChance = stats.dodgeChance;
                so.moveSpeed = stats.moveSpeed;
                so.leves = stats.leves;
                so.meleeDamage = stats.meleeDamage;
                so.rangedDamage = stats.rangedDamage;
                so.attackSpeed = stats.attackSpeed;
                so.dameMultiplier = stats.dameMultiplier;
                so.criticalChance = stats.criticalChance;
                so.Range = stats.Range;
                so.lifeSteal = stats.lifeSteal;
                so.healPerHit = stats.healPerHit;
                so.money = stats.money;

                // Đánh dấu Asset SO là đã thay đổi (Dirty)
                EditorUtility.SetDirty(so);
                anyChange = true;
                Debug.Log($"[Import] Đã cập nhật vĩnh viễn: {so.name}");
            }
        }

        // 3.4 LƯU CÁC THAY ĐỔI
        if (anyChange)
        {
            AssetDatabase.SaveAssets(); // Bắt buộc phải gọi để lưu thay đổi vào file .asset
            AssetDatabase.Refresh();
            Debug.Log("Hoàn thành Import JSON. Dữ liệu đã được lưu vĩnh viễn vào các SO Assets.");
        }
    }
}