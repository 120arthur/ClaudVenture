namespace ClaudeVenture.Core.StateMachine
{
    public interface IState
    {
        #region Methods

        void InitializeState();

        void EnterState();

        void UpdateState();

        void FixedUpdateState();

        void ExitState();

        void CheckSwitchStates();

        #endregion
    }
}
