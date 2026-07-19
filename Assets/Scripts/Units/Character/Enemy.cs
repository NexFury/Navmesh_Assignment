using UnityEngine;

namespace com.Goosebump.Prototype
{
    public class Enemy : Character
    {
        private Vector3 spawnPoint;

        protected override void Awake()
        {
            base.Awake();
            spawnPoint = transform.position;
        }

        protected override void UpdateIdleState()
        {
            searchTime += Time.deltaTime;

            if(searchTime < searchInterval)
                return;
            
            searchTime = 0;

            Character enemy = FindClosestEnemy();

            if (enemy == null)
                return;

            currentTarget = enemy;
            MoveUnit(enemy.transform.position);
            ChangeState(UnitState.ChasingEnemy);
        }
    }
}