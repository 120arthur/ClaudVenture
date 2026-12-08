using UnityEngine;

namespace ClaudeVenture.Player
{
    public sealed class PlayerStateContext
    {
        #region Properties

        public Animator Animator { get; set; }
        public PlayerInputReader Input { get; set; }
        public PlayerMotor Motor { get; set; }

        public float WalkSpeed { get; set; }
        public float RunSpeed { get; set; }
        public float AirControl { get; set; }

        public PlayerIdleState IdleState { get; set; }
        public PlayerWalkState WalkState { get; set; }
        public PlayerRunState RunState { get; set; }
        public PlayerJumpState JumpState { get; set; }
        public PlayerFallState FallState { get; set; }

        #endregion
    }
}
