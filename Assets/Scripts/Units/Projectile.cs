using UnityEngine;

namespace com.Goosebump.Prototype
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] float speed = 5f;

        private Unit target;
        private float damage;
        private Team ownerTeam;

        public void Initialize(Unit target,
                            float damage,
                            Team ownerTeam)
        {
            this.target = target;
            this.damage = damage;
            this.ownerTeam = ownerTeam;
        }

        private void Update()
        {
            if (target == null || !target.isAlive)
            {
                ProjectilePool.Instance.ReleaseBullet(this);
                return;
            }

            transform.position = Vector3.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<Character>(out Character character))
            {
                if (character.Team == ownerTeam)
                    return;

                character.TakeDamage(damage);

                ProjectilePool.Instance.ReleaseBullet(this);
                return;
            }

            if (other.TryGetComponent<Turret>(out Turret turret))
            {
                // Ignore friendly tower if needed

                turret.TakeDamage(damage);

                ProjectilePool.Instance.ReleaseBullet(this);
                return;
            }

            // Hit wall/floor/etc.
            ProjectilePool.Instance.ReleaseBullet(this);
        }
    }
}