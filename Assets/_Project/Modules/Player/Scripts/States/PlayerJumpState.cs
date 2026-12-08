using ClaudeVenture.Core.StateMachine;

namespace ClaudeVenture.Player
{
    public sealed class PlayerJumpState : BaseState<PlayerStateContext>
    {
        #region Constructors

        public PlayerJumpState(PlayerStateContext context, StateCore core) : base(context, core)
        {
        }

        #endregion

        #region State Lifecycle

        public override void EnterState()
        {
            Context.Animator.SetTrigger(PlayerAnimations.JUMP);
            Context.Motor.StartJump();
        }

        public override void UpdateState()
        {
            Context.Motor.Move(Context.Motor.GroundSpeed * Context.AirControl);
        }

        public override void CheckSwitchStates()
        {
            if (Context.Motor.VerticalVelocity <= 0f)
            {
                SwitchState(Context.FallState);
            }
        }

        #endregion
    }
}
