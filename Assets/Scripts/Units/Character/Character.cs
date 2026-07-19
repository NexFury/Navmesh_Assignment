using System;
using UnityEngine;
using UnityEngine.AI;

namespace com.Goosebump.Prototype
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class Character : Unit
    {
        [SerializeField] protected CharacterAnimatorController characterAnimatorController;
        [SerializeField] protected NavMeshAgent agent;
        [SerializeField] private Transform firePoint;

        [SerializeField] private AttackType attackType;
        [SerializeField] private float attackRange = 2f, attackDamage = 10f, attackCooldown = 1f, searchRadius = 10f;

        private readonly Collider[] hitCollider = new Collider[10];

        protected Vector3 objectivePosition, lastTargetPos;
        protected readonly float searchInterval = 0.2f;
        protected float searchTime;
        private float attackTime;
        private bool isOnOffMeshLink;

        private UnitState state;

        protected virtual void Awake() => agent = GetComponent<NavMeshAgent>();

        void Start() => state = UnitState.Idle;

        private void Update()
        {
            UpdateOffMeshLink();

            switch(state)
            {
                case UnitState.Idle:
                    UpdateIdleState();
                    break;
                case UnitState.MovingToObjective:
                    UpdateMovingToObjective();
                    break;
                case UnitState.ChasingEnemy:
                    UpdateChasingEnemy();
                    break;
                case UnitState.AttackingObjective:
                    UpdateAttackingObjective();
                    break;
                case UnitState.AttackingEnemy:
                    UpdateAttackingEnemy();
                    break;
            }
        }

        private void UpdateOffMeshLink()
        {
            if (agent.isOnOffMeshLink == isOnOffMeshLink)
                return;

            isOnOffMeshLink = agent.isOnOffMeshLink;

            characterAnimatorController.ClimbLadder(isOnOffMeshLink);
        }

        protected virtual void UpdateIdleState()
        {
            //If enemy return to original position
            //If ally, do nothing
        }

        private void UpdateMovingToObjective()
        {
            // 1. Am I still moving?
            if (!HasReachedDestination())
            {
                // Search for enemies every searchInterval
                SearchForEnemyPeriodic();
                return;
            }

            StopMoving();
            ChangeState(UnitState.AttackingObjective);
        }

        private void UpdateChasingEnemy()
        {
            if (currentTarget == null || !currentTarget.isAlive)
            {
                ResumeObjective();
                return;
            }

            if ((currentTarget.transform.position - lastTargetPos).sqrMagnitude > 0.25f)
            {
                lastTargetPos = currentTarget.transform.position;
                MoveUnit(lastTargetPos);
            }

            if (IsInAttackRange(currentTarget))
            {
                StopMoving();
                ChangeState(UnitState.AttackingEnemy);
            }
        }

        private void UpdateAttackingEnemy()
        {
            if (currentTarget == null || !currentTarget.isAlive)
            {
                ResumeObjective();
                return;
            }

            if (!IsInAttackRange(currentTarget))
            {
                ChangeState(UnitState.ChasingEnemy);
                MoveUnit(currentTarget.transform.position);
                return;
            }

            attackTime += Time.deltaTime;

            if (attackTime >= attackCooldown)
            {
                attackTime = 0;
                Attack(currentTarget);
            }
        }

        private void UpdateAttackingObjective()
        {
            if (objective == null || !objective.isAlive)
            {
                ChangeState(UnitState.Idle);
                return;
            }

            if (!IsInAttackRange(objective))
            {
                ChangeState(UnitState.MovingToObjective);
                MoveUnit(objectivePosition);
                return;
            }

            attackTime += Time.deltaTime;

            if (attackTime >= attackCooldown)
            {
                attackTime = 0;
                Attack(objective);
            }
        }

        private void ResumeObjective()
        {
            currentTarget = null;

            if (objective == null || !objective.isAlive)
            {
                ChangeState(UnitState.Idle);
                return;
            }

            if (IsInAttackRange(objective))
                ChangeState(UnitState.AttackingObjective);
            else
            {
                MoveUnit(objectivePosition);
                ChangeState(UnitState.MovingToObjective);
            }
        }

        private bool IsInAttackRange(Unit target)
        {
            if (target == null)
                return false;

            float distanceSqr = (target.transform.position - transform.position).sqrMagnitude;

            float range = attackRange;

            if(attackType == AttackType.Ranged) range *= 4;

            return distanceSqr <= range * range;
        }

        private bool HasReachedDestination()
        {
            if (agent.pathPending)
                return false;

            if (agent.remainingDistance > agent.stoppingDistance)
                return false;

            if (agent.hasPath && agent.velocity.sqrMagnitude > 0.01f)
                return false;

            return true;
        }

        protected void SearchForEnemyPeriodic()
        {
            searchTime += Time.deltaTime;

            if (searchTime <= searchInterval)
                return;

            searchTime = 0;
            SearchForEnemy();
        }

        protected void SearchForEnemy()
        {
            if(state == UnitState.AttackingEnemy) return;

            Character enemy = FindClosestEnemy();

            if (enemy == null || enemy == currentTarget) return;

            currentTarget = enemy;
            MoveUnit(currentTarget.transform.position);
            ChangeState(UnitState.ChasingEnemy);
        }

        protected Character FindClosestEnemy()
        {
            int colliderCount = Physics.OverlapSphereNonAlloc(transform.position, searchRadius, hitCollider);

            Character closestEnemy = null;
            float closestDistanceSqr = Mathf.Infinity;

            for (int i = 0; i < colliderCount; i++)
            {
                if (!hitCollider[i].TryGetComponent<Character>(out var other))
                    continue;

                if (!other.isAlive)
                    continue;

                if (other.Team == Team)
                    continue;

                float distanceSqr = (other.transform.position - transform.position).sqrMagnitude;

                if (distanceSqr < closestDistanceSqr)
                {
                    closestDistanceSqr = distanceSqr;
                    closestEnemy = other;
                }
            }
            return closestEnemy;
        }

        public virtual void MoveUnit(Vector3 destination)
        {
            agent.isStopped = false;
            agent.SetDestination(destination);
            SetMoving(true);
        }

        private void StopMoving()
        {
            agent.isStopped = true;
            agent.ResetPath();
            SetMoving(false);
        }

        protected void ChangeState(UnitState newState)
        {
            if (state == newState)
                return;
            
            if((state == UnitState.AttackingObjective || state == UnitState.AttackingEnemy) && newState != UnitState.AttackingObjective && newState != UnitState.AttackingEnemy)
                characterAnimatorController.StopAttack();

            state = newState;

            if (newState == UnitState.AttackingEnemy || newState == UnitState.AttackingObjective) attackTime = 0f;
        }

        private void SetMoving(bool moving) => characterAnimatorController.MoveAnim(moving);

        protected virtual void Attack(Unit target)
        {
            currentTarget = target;
            characterAnimatorController.AttackAnim();
        }

        public void DealDamage()
        {
            switch(attackType)
            {
                case AttackType.Melee:
                    DealDamage(currentTarget, attackDamage);
                    break;
                case AttackType.Ranged:
                    ShootProjectiles();
                    break;
            }
        }

        private void ShootProjectiles()
        {
            if (currentTarget == null)
                return;

            Projectile projectile = ProjectilePool.Instance.GetBullet();

            projectile.transform.position = firePoint.position;
            projectile.transform.rotation =
                Quaternion.LookRotation(currentTarget.transform.position - firePoint.position);

            projectile.Initialize(currentTarget, attackDamage, Team);
        }

        //Execute on unit dead
        protected override void DestroyUnit()
        {
            base.DestroyUnit();
            StopMoving();
            agent.enabled = health.CurrentHealth <= 0;
            characterAnimatorController.DieAnim();
            enabled = false;
        }
    }

    public enum AttackType
    {
        Melee, Ranged
    }

    public enum UnitState
    {
        Idle, MovingToObjective, ChasingEnemy, AttackingObjective, AttackingEnemy
    }
}