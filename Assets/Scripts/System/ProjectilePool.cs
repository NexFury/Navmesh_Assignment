using UnityEngine;
using UnityEngine.Pool;

namespace com.Goosebump.Prototype
{
    public class ProjectilePool : MonoBehaviour
    {
        public static ProjectilePool Instance;

        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private Transform poolParent;
        private ObjectPool<Projectile> projectilePool;

        private int defaultProjectileCount = 10, maxProjectileCount = 20;

        void Awake() => Instance = this;

        void Start()
        {
            projectilePool = new(
                            InstantiateProjectile,
                            GetProjectile,
                            ReleaseProjectile,
                            DestroyProjectile,
                            false, defaultProjectileCount, maxProjectileCount);
        }

        #region Pool Functions

        private Projectile InstantiateProjectile() => Instantiate(projectilePrefab, poolParent);

        private void GetProjectile(Projectile unit) => unit.gameObject.SetActive(true);

        private void ReleaseProjectile(Projectile unit) => unit.gameObject.SetActive(false);

        private void DestroyProjectile(Projectile unit) => Destroy(unit.gameObject);

        #endregion
    
        public Projectile GetBullet() => projectilePool.Get();
        public void ReleaseBullet(Projectile projectile) => projectilePool.Release(projectile);
    }
}