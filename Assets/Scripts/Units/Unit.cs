using System;
using UnityEngine;

namespace com.Goosebump.Prototype
{
    public abstract class Unit : MonoBehaviour
    {
        [SerializeField] protected Health health;
        [SerializeField] protected Team team;

        public bool isAlive => health.CurrentHealth > 0;

        protected Unit objective, currentTarget;
        public Unit CurrentTarget => currentTarget;
        public Team Team => team;

        public static event Action<Team> OnDie;

        public virtual void TakeDamage(float damage)
        {
            health.TakeDamage(damage);

            if (!isAlive)
                DestroyUnit();
        }

        protected virtual void DealDamage(Unit target, float damageAmount)
        {
            if (currentTarget == null)
                return;

            if (!currentTarget.isAlive)
                return;

            currentTarget.TakeDamage(damageAmount);
        }

        protected virtual void DestroyUnit()
        {
            OnDie?.Invoke(team);
        }
    }

    public enum Team
    {
        Ally, Enemy
    }
}