using System.Collections.Generic;
using UnityEngine;

namespace ClaudeVenture.Core.StateMachine
{
    public class StateCore
    {
        #region Private Fields

        private readonly HashSet<IState> _initializedStates = new HashSet<IState>();

        #endregion

        #region Properties

        public IState CurrentState { get; private set; }

        public IState PreviousState { get; private set; }

        #endregion

        #region Public Methods

        public void Begin(IState initialState)
        {
            if (initialState == null)
            {
                Debug.LogError("StateCore.Begin called with a null state.");
                return;
            }

            PreviousState = null;
            CurrentState = null;
            SwitchState(initialState);
        }

        public void SwitchState(IState newState)
        {
            if (newState == null)
            {
                Debug.LogError("StateCore.SwitchState called with a null state.");
                return;
            }

            PreviousState = CurrentState;

            if (CurrentState != null)
            {
                CurrentState.ExitState();
            }

            CurrentState = newState;

            if (_initializedStates.Add(newState))
            {
                newState.InitializeState();
            }

            CurrentState.EnterState();
        }

        public void TickUpdate()
        {
            if (CurrentState == null)
            {
                return;
            }

            CurrentState.UpdateState();
            CurrentState.CheckSwitchStates();
        }

        public void TickFixedUpdate()
        {
            if (CurrentState == null)
            {
                return;
            }

            CurrentState.FixedUpdateState();
        }

        #endregion
    }
}
