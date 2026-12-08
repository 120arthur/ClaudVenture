using UnityEngine;

namespace ClaudeVenture.Player
{
    public sealed class PlayerMotor
    {
        #region Constants

        private const float GROUND_STICK_VELOCITY = -2f;
        private const float INPUT_DEAD_ZONE = 0.1f;

        #endregion

        #region Private Fields

        private readonly CharacterController _controller;
        private readonly PlayerInputReader _input;
        private readonly Transform _camera;
        private readonly Transform _model;
        private readonly float _jumpHeight;
        private readonly float _gravity;
        private readonly float _rotationSpeed;

        #endregion

        #region Properties

        public float VerticalVelocity { get; private set; }
        public float GroundSpeed { get; private set; }

        public bool IsGrounded
        {
            get { return _controller.isGrounded; }
        }

        public bool HasMoveInput
        {
            get { return _input.Move.sqrMagnitude > INPUT_DEAD_ZONE * INPUT_DEAD_ZONE; }
        }

        #endregion

        #region Constructors

        public PlayerMotor(CharacterController controller, PlayerInputReader input, Transform camera, Transform model,
            float jumpHeight, float gravity, float rotationSpeed)
        {
            _controller = controller;
            _input = input;
            _camera = camera;
            _model = model;
            _jumpHeight = jumpHeight;
            _gravity = gravity;
            _rotationSpeed = rotationSpeed;
        }

        #endregion

        #region Public Methods

        public void Move(float speed)
        {
            if (IsGrounded)
            {
                GroundSpeed = speed;
            }

            Vector3 direction = GetCameraRelativeDirection();

            if (direction.sqrMagnitude > 0f && speed > 0f)
            {
                Quaternion target = Quaternion.LookRotation(direction);
                _model.rotation = Quaternion.RotateTowards(_model.rotation, target, _rotationSpeed * Time.deltaTime);
            }

            if (IsGrounded && VerticalVelocity < 0f)
            {
                VerticalVelocity = GROUND_STICK_VELOCITY;
            }

            VerticalVelocity += _gravity * Time.deltaTime;

            Vector3 velocity = direction * speed;
            velocity.y = VerticalVelocity;
            _controller.Move(velocity * Time.deltaTime);
        }

        public void StartJump()
        {
            VerticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
        }

        #endregion

        #region Private Methods

        private Vector3 GetCameraRelativeDirection()
        {
            Vector2 input = Vector2.ClampMagnitude(_input.Move, 1f);
            Vector3 forward = Vector3.ProjectOnPlane(_camera.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(_camera.right, Vector3.up).normalized;
            return forward * input.y + right * input.x;
        }

        #endregion
    }
}
