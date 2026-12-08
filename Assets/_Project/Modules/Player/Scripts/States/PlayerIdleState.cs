using ClaudeVenture.Core.StateMachine;

namespace ClaudeVenture.Player
{
    public sealed class PlayerIdleState : BaseState<PlayerStateContext>
    {
        #region Constructors

        public PlayerIdleState(PlayerStateContext context, StateCore core) : base(context, core)
        {
        }

        #endregion

        #region State Lifecycle

        public override void UpdateState()
        {
            Context.Motor.Move(0f);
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
            else if (Context.Motor.HasMoveInput)
            {
                if (Context.Input.IsRunHeld)
                {
                    SwitchState(Context.RunState);
                }
                else
                {
                    SwitchState(Context.WalkState);
                }
            }
        }

        #endregion
    }
}
