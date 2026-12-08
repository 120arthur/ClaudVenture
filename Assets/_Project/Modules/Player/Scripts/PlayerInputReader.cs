using UnityEngine;
using UnityEngine.InputSystem;

namespace ClaudeVenture.Player
{
    public class PlayerInputReader : MonoBehaviour
    {
        #region Constants

        private const string MAP_NAME = "Player";
        private const string MOVE_ACTION = "Move";
        private const string RUN_ACTION = "Run";
        private const string JUMP_ACTION = "Jump";

        #endregion

        #region Private Fields

        [SerializeField] private InputActionAsset _actions;

        private InputActionMap _map;
        private InputAction _move;
        private InputAction _run;
        private InputAction _jump;

        #endregion

        #region Properties

        public Vector2 Move
        {
            get { return _move.ReadValue<Vector2>(); }
        }

        public bool IsRunHeld
        {
            get { return _run.IsPressed(); }
        }

        public bool JumpPressed
        {
            get { return _jump.WasPressedThisFrame(); }
        }

        #endregion

        #region Lifecycle

        private void Awake()
        {
            if (_actions == null)
            {
                Debug.LogError("PlayerInputReader: Input Actions asset is not assigned.", this);
                enabled = false;
                return;
            }

            _map = _actions.FindActionMap(MAP_NAME, true);
            _move = _map.FindAction(MOVE_ACTION, true);
            _run = _map.FindAction(RUN_ACTION, true);
            _jump = _map.FindAction(JUMP_ACTION, true);
        }

        private void OnEnable()
        {
            _map.Enable();
            SetCursorLocked(true);
        }

        private void OnDisable()
        {
            _map.Disable();
            SetCursorLocked(false);
        }

        private void Update()
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                SetCursorLocked(false);
            }
            else if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                SetCursorLocked(true);
            }
        }

        #endregion

        #region Private Methods

        private void SetCursorLocked(bool locked)
        {
            if (locked)
            {
                Cursor.lockState = CursorLockMode.Locked;
            }
            else
            {
                Cursor.lockState = CursorLockMode.None;
            }

            Cursor.visible = !locked;
        }

        #endregion
    }
}
