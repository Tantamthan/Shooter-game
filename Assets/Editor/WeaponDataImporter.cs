// File: Assets/Editor/WeaponDataImporter.cs

using UnityEngine;
using UnityEditor;
using System.Linq;

// **********************************************
// Đảm bảo WeaponDatas và WeaponDatabase được định nghĩa hoặc truy cập được
// Nếu bạn đặt chúng trong WeaponManager.cs, bạn cần đưa chúng ra ngoài hoặc định nghĩa lại TẠI ĐÂY
// **********************************************
[System.Serializable]
public class WeaponDatas
{
    public string weaponName;
    public float damage = 10f;
    public float cooldown = 1f;
    public int price;

    // Cho ranged
    public float projectileSpeed;

    // Cho melee
    public float attackRadius = 1f;
    public float knockbackForce;
}

[System.Serializable]
public class WeaponDatabase
{
    public WeaponDatas[] weapons;
}
// **********************************************


public class WeaponDataImporter : EditorWindow
{
    [MenuItem("Tools/Weapon Data/Import Weapon Stats from JSON")]
    public static void ShowWindow()
    {
        GetWindow<WeaponDataImporter>("Weapon JSON Importer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Công cụ nhập Stats Vũ khí từ JSON", EditorStyles.boldLabel);

        if (GUILayout.Button("Import & Gán Vĩnh Viễn Stats Vũ khí"))
        {
            ImportAndSaveStats();
        }

        EditorGUILayout.Space(10);
        EditorGUILayout.HelpBox("Thao tác này sẽ ghi đè dữ liệu Base Stats trong tất cả các ScriptableObject WeaponData.", MessageType.Warning);
    }

    private static void ImportAndSaveStats()
    {
        // 1. Load và Parse JSON
        TextAsset jsonFile = Resources.Load<TextAsset>("Weapon/Data");
        if (jsonFile == null)
        {
            Debug.LogError("Không tìm thấy file: Resources/Weapon/Data. Đã bỏ qua Import.");
            return;
        }

        WeaponDatabase db = JsonUtility.FromJson<WeaponDatabase>(jsonFile.text);
        if (db?.weapons == null || db.weapons.Length == 0) return;

        // 2. Tìm tất cả ScriptableObject WeaponData trong Project
        string[] guids = AssetDatabase.FindAssets("t:WeaponData"); // Giả sử tên class SO là WeaponData
        bool anyChange = false;

        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            WeaponData so = AssetDatabase.LoadAssetAtPath<WeaponData>(assetPath);

            if (so == null || string.IsNullOrEmpty(so.weaponName)) continue; // Kiểm tra so.weaponName để tránh lỗi null

            string targetName = so.weaponName.ToLower();

            // 3. Tìm stats tương ứng trong JSON (Kiểm tra null an toàn)
            var stats = db.weapons.FirstOrDefault(c =>
                c != null && c.weaponName != null && c.weaponName.ToLower() == targetName
            );

            if (stats != null)
            {
                // 4. GÁN DỮ LIỆU VĨNH VIỄN
                so.damage = stats.damage;
                so.cooldown = stats.cooldown;
                so.price = stats.price;
                so.projectileSpeed = stats.projectileSpeed;
                so.attackRadius = stats.attackRadius;
                so.knockbackForce = stats.knockbackForce;

                // Lưu lại thay đổi
                EditorUtility.SetDirty(so);
                anyChange = true;
                Debug.Log($"[Weapon Import] Đã cập nhật vĩnh viễn: {so.weaponName}");
            }
        }

        // 5. LƯU CÁC THAY ĐỔI
        if (anyChange)
        {
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Hoàn thành Import JSON vũ khí. Dữ liệu đã được lưu vĩnh viễn.");
        }
    }
}