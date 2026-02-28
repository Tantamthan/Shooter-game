using UnityEngine;


public class Meele : WeaponController
{
    // Bỏ biến 'private WeaponController weapon;' vì class này CHÍNH LÀ WeaponController rồi.

    public AudioClip swingSound;
    private float dmg;
    void OnEnable()
    {
        if (SoundManager.Instance != null && swingSound != null)
        {
            SoundManager.Instance.PlayRandomPitch(swingSound, 0.6f);
        }
    }

    // Bỏ hàm Start() cũ vì không cần tìm component ở parent nữa
    public void setDmg(float damage)
    {
        dmg = damage;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Boss"))
        {
            BossSilme attack = other.GetComponent<BossSilme>();
            if (attack != null)
            {
                Debug.Log("Hit Boss");
                attack.TakeDamage(dmg);

            }

            DioBoss dioAttack = other.GetComponent<DioBoss>();
            if (dioAttack != null)
            {
                Debug.Log("Hit Boss Dio");
                dioAttack.TakeDamage(dmg);
            }
            MikuBossController miku = other.GetComponent<MikuBossController>();
            if (miku != null)
            {
                Debug.Log("Hit Boss Dio");
                miku.TakeDamage(dmg);
            }

        }
        if (other.CompareTag("Enemy"))
        {
            HealEnemy enemyHealth = other.GetComponent<HealEnemy>();
            if (enemyHealth != null)
            {

                enemyHealth.TakeDamage(dmg);
            }

        }

    }
}