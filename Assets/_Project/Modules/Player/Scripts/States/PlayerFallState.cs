using ClaudeVenture.Core.StateMachine;

namespace ClaudeVenture.Player
{
    public sealed class PlayerFallState : BaseState<PlayerStateContext>
    {
        #region Constructors

        public PlayerFallState(PlayerStateContext context, StateCore core) : base(context, core)
        {
        }

        #endregion

        #region State Lifecycle

        public override void UpdateState()
        {
            Context.Motor.Move(Context.Motor.GroundSpeed * Context.AirControl);
        }

        public override void CheckSwitchStates()
        {
            if (!Context.Motor.IsGrounded)
            {
                return;
            }

            if (!Context.Motor.HasMoveInput)
            {
                SwitchState(Context.IdleState);
            }
            else if (Context.Input.IsRunHeld)
            {
                SwitchState(Context.RunState);
            }
            else
            {
                SwitchState(Context.WalkState);
            }
        }

        #endregion
    }
}
