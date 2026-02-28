using UnityEngine;
    public class Bullet : WeaponController
    {
        public float speed = 10f;
        public float lifeTime = 2f;
        private float dmg;
        private Vector2 direction;
        private float distan = 0f;
        private float Range;
        public AudioClip shootSound;
        void OnEnable()
        {

            if (SoundManager.Instance != null && shootSound != null)
            {

                SoundManager.Instance.PlayRandomPitch(shootSound, 0.5f);
            }
        }

        public void SetDirection(Vector2 dir, float range)
        {
            Range = range;
            distan = 0f;
            direction = dir.normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            // Gán rotation cho đạn
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
        void Update()
        {
            // di chuyển
            float move = speed * Time.deltaTime;
            transform.Translate(direction * move, Space.World);
            distan += move;
            // countdown
            if (distan > Range)
            {
                PoolManager.Instance.Despawn(gameObject); // Trả về pool
            }
        }
        public void setDamage(float damage)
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

            PoolManager.Instance.Despawn(gameObject);
            DioBoss dioAttack = other.GetComponent<DioBoss>();
            if (dioAttack != null)
            {
                Debug.Log("Hit Boss Dio");
                dioAttack.TakeDamage(dmg);
            }
            MikuBossController Miku = other.GetComponent<MikuBossController>();
            if (Miku != null)
            {
                Debug.Log("Hit Boss Miku");
               Miku.TakeDamage(dmg);
            }
        }
        if (other.CompareTag("Enemy"))
            {
                HealEnemy enemyHealth = other.GetComponent<HealEnemy>();
                if (enemyHealth != null)
                {

                    enemyHealth.TakeDamage(dmg);
                }
            MinionElite mini = other.GetComponent<MinionElite>();

            // --- SỬA LỖI Ở ĐÂY: Phải check 'mini' chứ không phải 'enemyHealth' ---
            if (mini != null)
            {
                mini.TakeDamage(dmg);
                PoolManager.Instance.Despawn(gameObject);
                return;
            }
        }

        }
}
