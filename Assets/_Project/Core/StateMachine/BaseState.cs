namespace ClaudeVenture.Core.StateMachine
{
    public abstract class BaseState<TContext> : IState
    {
        #region Private Fields

        private readonly TContext _context;
        private readonly StateCore _core;

        #endregion

        #region Properties

        protected TContext Context
        {
            get { return _context; }
        }

        protected StateCore Core
        {
            get { return _core; }
        }

        #endregion

        #region Constructors

        protected BaseState(TContext context, StateCore core)
        {
            _context = context;
            _core = core;
        }

        #endregion

        #region Public Methods

        public virtual void InitializeState()
        {
        }

        public virtual void EnterState()
        {
        }

        public virtual void UpdateState()
        {
        }

        public virtual void FixedUpdateState()
        {
        }

        public virtual void ExitState()
        {
        }

        public virtual void CheckSwitchStates()
        {
        }

        #endregion

        #region Protected Methods

        protected void SwitchState(IState newState)
        {
            _core.SwitchState(newState);
        }

        #endregion
    }
}
