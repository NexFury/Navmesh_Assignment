using UnityEngine;

namespace com.Goosebump.Prototype
{
    public class Ally : Character
    {
        private int unitId;

        protected override void UpdateIdleState()
        {
            if(characterAnimatorController.IsAttacking)
                characterAnimatorController.StopAttack();
            
            characterAnimatorController.MoveAnim(false);
        }

        public void Warp(Vector3 position)
        {
            agent.Warp(position);
        }

        public void BeginAttack(Turret tower, int index, int totalUnits)
        {
            objective = tower;
            unitId = index;


            Vector3 attackPosition = GetAttackPosition(objective.transform, index, totalUnits);
            ChangeState(UnitState.MovingToObjective);
            objectivePosition = attackPosition;
            MoveUnit(attackPosition);

            SearchForEnemy();
        }

        private Vector3 GetAttackPosition(Transform targetPos, int index, int totalUnits)
        {
            const float radius = 1.2f;

            float angle = 360f / totalUnits * index;

            Vector3 offset = Quaternion.Euler(0, angle, 0) * Vector3.forward * radius;

            return targetPos.position + offset;
        }
    }
}