using UnityEngine;

namespace com.Goosebump.Prototype
{
    [RequireComponent(typeof(Animator))]
    public class CharacterAnimatorController : MonoBehaviour
    {
        [SerializeField] private Animator animator;

        private Character character;
        public bool IsAttacking => animator.GetCurrentAnimatorStateInfo(0).IsName("Attack");

        void Awake()
        {
            if(animator == null)
                animator = GetComponent<Animator>();
            character = GetComponentInParent<Character>();
        }

        public void ClimbLadder(bool shouldClimb) => animator.SetBool("IsClimbing", shouldClimb);

        public void AttackAnim() => animator.SetTrigger("Attack");

        public void StopAttack() => animator.SetTrigger("stopAttack");

        public void MoveAnim(bool shouldMove) => animator.SetBool("IsMoving", shouldMove);

        public void DieAnim() => animator.SetTrigger("Die");

        //On-Animation Event (Melee only)
        public void AttackHit() => character.DealDamage();
    }
}
