using JetBrains.Annotations;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    public WeaponData weaponData { get; private set; }
    protected float currentCooldown;
    public bool isAttack = false;
    public Transform posWeapon;
    public BoxCollider2D capsuleCollider;

    public void Start()
    {
        if (weaponData != null && weaponData.weaponType == WeaponType.Melee)
        {
            capsuleCollider = GetComponent<BoxCollider2D>();
            if (capsuleCollider != null)
            {
                capsuleCollider.enabled = false;
            }
        }
    }

    public void Initialize(WeaponData data)
    {
        weaponData = data;
    }

    public void SetTarget(Vector3 dir)
    {
        // Tính góc theo arctangent
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        // Gán rotation cho vũ khí
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // Lật hình ảnh nếu góc quay quá lớn để tránh vũ khí bị lộn ngược
        if (angle >= 90f || angle <= -90f)
        {
            transform.localScale = new Vector3(1, -1, 1);
        }
        else
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
    }

    public void Tick(Transform target)
    {
        currentCooldown -= Time.deltaTime;

        // Thêm điều kiện: Chỉ tấn công khi Cooldown xong VÀ có mục tiêu
        if (currentCooldown <= 0 && target != null)
        {
            isAttack = true;
            PerformAttack(target);

            // Reset cooldown
            if (PlayerStats.Instance != null && weaponData != null)
            {
                currentCooldown = weaponData.cooldown * 100f / (PlayerStats.Instance.attackSpeed + 100);
            }
            else
            {
                currentCooldown = 1f; // Giá trị mặc định nếu lỡ PlayerStats null
            }
        }
    }

    public void PerformAttack(Transform target)
    {
        // --- SỬA LỖI QUAN TRỌNG ---
        // Nếu Game Object này đang bị tắt (inactive), dừng ngay lập tức.
        // Điều này ngăn chặn lỗi: "Coroutine couldn't be started..."
        if (!gameObject.activeInHierarchy) return;
        // --------------------------

        if (weaponData == null) return;

        if (weaponData.weaponType == WeaponType.Ranged)
        {
            // XỬ LÝ ĐÁNH XA
            if (PoolManager.Instance == null) return;

            // Lấy đạn từ pool
            GameObject bullet = PoolManager.Instance.Get(weaponData.projectilePrefab);
            isAttack = false;

            Vector3 spawnPos = (posWeapon != null) ? posWeapon.position : transform.position;

            // Reset vị trí
            bullet.transform.position = spawnPos;

            // Hướng bắn
            Vector3 dir = (target.position - spawnPos).normalized;
            Bullet BulletScript = bullet.GetComponent<Bullet>();

            if (BulletScript != null)
            {
                if (PlayerStats.Instance != null)
                {
                    BulletScript.SetDirection(dir, PlayerStats.Instance.Range);
                }
                float dmg = CalculateDamage();
                BulletScript.setDamage(dmg);
            }
        }
        else
        {
            // XỬ LÝ CẬN CHIẾN (MELEE)
            if (capsuleCollider == null)
            {
                capsuleCollider = GetComponent<BoxCollider2D>();
            }

            if (capsuleCollider != null)
            {
                capsuleCollider.enabled = true;
            }

            // Vì đã check activeInHierarchy ở đầu hàm, dòng này giờ đã an toàn

            StartCoroutine(MeleeAttackRoutine(target));
        }
    }

    public virtual float CalculateDamage()
    {
        // 1. Kiểm tra Null ngay đầu hàm để tránh crash
        if (weaponData == null)
        {
            // Debug.LogWarning("CalculateDamage: WeaponData bị Null! Trả về 0.");
            return 0;
        }

        if (PlayerStats.Instance == null)
        {
            // Debug.LogWarning("CalculateDamage: PlayerStats chưa khởi tạo! Trả về damage gốc.");
            return weaponData.damage;
        }

        // 2. Bắt đầu tính toán
        float baseDmg = weaponData.damage;
        float bonusDmg = 0;

        // Cộng thêm damage từ chỉ số nhân vật (Melee/Ranged)
        if (weaponData.weaponType == WeaponType.Melee)
        {
            bonusDmg = PlayerStats.Instance.meleeDamage * 2;
        }
        else
        {
            bonusDmg = PlayerStats.Instance.rangedDamage * 2;
        }

        float totalDmg = baseDmg + bonusDmg;

        // 3. Nhân với Damage Multiplier
        totalDmg += totalDmg * PlayerStats.Instance.dameMultiplier;

        // 4. Tính Critical (Chí mạng)
        if (Random.value < PlayerStats.Instance.criticalChance)
        {
            totalDmg *= 2;
        }

        return totalDmg;
    }

    private IEnumerator MeleeAttackRoutine(Transform target)
    {
        // Lưu vị trí ban đầu (Local position so với Player)
        Vector3 Startpos = transform.localPosition;
        Meele ccc= GetComponent<Meele>();
        ccc.setDmg(CalculateDamage());
        // Tính hướng đâm (Cần cẩn thận nếu target null giữa chừng, nhưng vector dir đã tính ở đây rồi nên ổn)
        Vector3 dir = Vector3.right; // Mặc định hướng phải nếu target lỗi
        if (target != null)
        {
            dir = (target.position - transform.position).normalized;
        }

        // Vị trí đâm tới
        Vector3 Attackpos = Startpos + (dir * weaponData.attackRadius);

        // Giai đoạn 1: Đâm tới
        float t = 0;
        while (t < 1f)
        {
            t += Time.deltaTime * 5f; // Tốc độ đâm
            transform.localPosition = Vector3.Lerp(Startpos, Attackpos, t);
            yield return null;
        }

        // Giai đoạn 2: Rút về
        t = 0;
        while (t < 1f)
        {
            t += Time.deltaTime * 5f; // Tốc độ rút
            transform.localPosition = Vector3.Lerp(Attackpos, Startpos, t);
            yield return null;
        }

        // Kết thúc đòn đánh
        if (capsuleCollider != null)
        {
            //capsuleCollider.enabled = false;
        }
        isAttack = false;
        transform.localPosition = Startpos; // Đảm bảo reset về đúng vị trí gốc
    }
}