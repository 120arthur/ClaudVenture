using ClaudeVenture.Core.StateMachine;

namespace ClaudeVenture.Player
{
    public sealed class PlayerRunState : BaseState<PlayerStateContext>
    {
        #region Constructors

        public PlayerRunState(PlayerStateContext context, StateCore core) : base(context, core)
        {
        }

        #endregion

        #region State Lifecycle

        public override void UpdateState()
        {
            Context.Motor.Move(Context.RunSpeed);
        }

        public override void CheckSwitchStates()
        {
            if (!Context.Motor.IsGrounded)
            {
                SwitchState(Context.FallState);
            }
            else if (Context.Input.JumpPressed)
            {
                SwitchState(Context.JumpState);
            }
            else if (!Context.Motor.HasMoveInput)
            {
                SwitchState(Context.IdleState);
            }
            else if (!Context.Input.IsRunHeld)
            {
                SwitchState(Context.WalkState);
            }
        }

        #endregion
    }
}
