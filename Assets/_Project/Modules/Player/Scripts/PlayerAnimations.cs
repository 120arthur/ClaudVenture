using UnityEngine;

namespace ClaudeVenture.Player
{
    public static class PlayerAnimations
    {
        #region Constants

        public static readonly int SPEED = Animator.StringToHash("Speed");
        public static readonly int JUMP = Animator.StringToHash("Jump");
        public static readonly int GROUNDED = Animator.StringToHash("Grounded");

        #endregion
    }
}
