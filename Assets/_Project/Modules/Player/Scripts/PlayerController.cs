using ClaudeVenture.Core.StateMachine;
using UnityEngine;

namespace ClaudeVenture.Player
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInputReader))]
    public class PlayerController : MonoBehaviour
    {
        #region Private Fields

        [Header("References")]
        [SerializeField] private Animator _animator;
        [SerializeField] private Transform _model;
        [SerializeField] private Transform _cameraTransform;

        [Header("Movement")]
        [Tooltip("Ground speed while walking, in m/s.")]
        [SerializeField, Min(0f)] private float _walkSpeed = 2f;
        [Tooltip("Ground speed while running, in m/s.")]
        [SerializeField, Min(0f)] private float _runSpeed = 5f;
        [Tooltip("Model turn speed, in degrees per second.")]
        [SerializeField, Min(0f)] private float _rotationSpeed = 720f;

        [Header("Air")]
        [Tooltip("Peak height of a jump, in meters.")]
        [SerializeField, Min(0f)] private float _jumpHeight = 1.2f;
        [Tooltip("Gravity acceleration (negative).")]
        [SerializeField] private float _gravity = -20f;
        [Tooltip("Fraction of the takeoff speed kept while airborne.")]
        [SerializeField, Range(0f, 1f)] private float _airControl = 1f;

        private const float SPEED_DAMP_TIME = 0.1f;

        private StateCore _stateCore;
        private CharacterController _controller;

        #endregion

        #region Lifecycle

        private void Awake()
        {
            if (_animator == null || _model == null || _cameraTransform == null)
            {
                Debug.LogError("PlayerController: Animator, Model and Camera Transform must be assigned.", this);
                enabled = false;
                return;
            }

            var input = GetComponent<PlayerInputReader>();
            _controller = GetComponent<CharacterController>();
            var controller = _controller;

            _stateCore = new StateCore();

            var context = new PlayerStateContext
            {
                Animator = _animator,
                Input = input,
                Motor = new PlayerMotor(controller, input, _cameraTransform, _model, _jumpHeight, _gravity, _rotationSpeed),
                WalkSpeed = _walkSpeed,
                RunSpeed = _runSpeed,
                AirControl = _airControl
            };

            context.IdleState = new PlayerIdleState(context, _stateCore);
            context.WalkState = new PlayerWalkState(context, _stateCore);
            context.RunState = new PlayerRunState(context, _stateCore);
            context.JumpState = new PlayerJumpState(context, _stateCore);
            context.FallState = new PlayerFallState(context, _stateCore);

            _stateCore.Begin(context.IdleState);
        }

        private void Update()
        {
            _stateCore.TickUpdate();

            Vector3 velocity = _controller.velocity;
            float horizontalSpeed = new Vector2(velocity.x, velocity.z).magnitude;
            _animator.SetFloat(PlayerAnimations.SPEED, horizontalSpeed, SPEED_DAMP_TIME, Time.deltaTime);
            _animator.SetBool(PlayerAnimations.GROUNDED, _controller.isGrounded);
        }

        #endregion
    }
}
