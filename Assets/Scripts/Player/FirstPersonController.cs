using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace StarterAssets
{
	[RequireComponent(typeof(CharacterController))]
#if ENABLE_INPUT_SYSTEM
	[RequireComponent(typeof(PlayerInput))]
#endif
	public class FirstPersonController : MonoBehaviour
	{
		[Header("Player")]
		public float MoveSpeed = 4.0f;
		public float SprintSpeed = 6.0f;
		public float RotationSpeed = 1.0f;
		public float SpeedChangeRate = 10.0f;

		[Space(10)]
		public float JumpHeight = 1.2f;
		public float Gravity = -15.0f;

		[Space(10)]
		public float JumpTimeout = 0.1f;
		public float FallTimeout = 0.15f;

		[Header("Player Grounded")]
		public bool Grounded = true;
		public float GroundedOffset = -0.14f;
		public float GroundedRadius = 0.5f;
		public LayerMask GroundLayers;

		[Header("Cinemachine")]
		public GameObject CinemachineCameraTarget;
		public float TopClamp = 90.0f;
		public float BottomClamp = -90.0f;

		[Header("Head Bob")]
		[Range(0.0f, 1.0f)]
		public float HeadMotionIntensity = 0.65f;
		public float WalkBobAmount = 0.03f;
		public float WalkBobStride = 2.6f;
		public float SprintBobAmount = 0.05f;
		public float SprintBobStride = 3.2f;
		public float IdleBreathingAmount = 0.004f;
		public float IdleBreathingSpeed = 1.4f;
		public float LandingBobAmount = 0.04f;
		public float LandingBobRecoverySpeed = 7.0f;
		public float HeadBobRollAmount = 0.6f;
		public float HeadBobSmooth = 10.0f;

		[Header("Ladder")]
		public bool CanClimb = true;
		public float ClimbSpeed = 3.0f;
		public bool IsClimbing { get; private set; } = false;
		private bool _isNearLadder = false;
		private Transform _ladderTransform;
		[SerializeField] private LayerMask ladderLayer;

		private float _cinemachineTargetPitch;
		private Vector3 _cameraTargetStartPosition;
		private float _headBobTimer;
		private float _breathingTimer;
		private float _headBobRoll;
		private float _landingBob;
		private bool _wasGrounded;

		private const string HeadMotionIntensityPreference = "HeadMotionIntensity";

		private float _speed;
		private float _rotationVelocity;
		private float _verticalVelocity;
		private float _terminalVelocity = 53.0f;

		private float _jumpTimeoutDelta;
		private float _fallTimeoutDelta;

	
#if ENABLE_INPUT_SYSTEM
		private PlayerInput _playerInput;
#endif
		private CharacterController _controller;
		private StarterAssetsInputs _input;
		private GameObject _mainCamera;

		private const float _threshold = 0.0001f;

		private bool IsCurrentDeviceMouse
		{
			get
			{
				#if ENABLE_INPUT_SYSTEM
				return _playerInput.currentControlScheme == "KeyboardMouse";
				#else
				return false;
				#endif
			}
		}

		private void Awake()
		{
			if (_mainCamera == null)
			{
				_mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
			}
		}

		private void Start()
		{
			_controller = GetComponent<CharacterController>();
			_input = GetComponent<StarterAssetsInputs>();
#if ENABLE_INPUT_SYSTEM
			_playerInput = GetComponent<PlayerInput>();
#else
			Debug.LogError( "Starter Assets package is missing dependencies. Please use Tools/Starter Assets/Reinstall Dependencies to fix it");
#endif

			_jumpTimeoutDelta = JumpTimeout;
			_fallTimeoutDelta = FallTimeout;

			if (CinemachineCameraTarget != null)
			{
				_cameraTargetStartPosition = CinemachineCameraTarget.transform.localPosition;
			}

			HeadMotionIntensity = Mathf.Clamp01(
				PlayerPrefs.GetFloat(HeadMotionIntensityPreference, HeadMotionIntensity)
			);
			_wasGrounded = Grounded;
		}

		public void SetHeadMotionIntensity(float intensity)
		{
			HeadMotionIntensity = Mathf.Clamp01(intensity);
			PlayerPrefs.SetFloat(HeadMotionIntensityPreference, HeadMotionIntensity);
		}

		private void Update()
		{
			if (IsClimbing)
			{
				if (!CanClimb)
				{
					StopClimbing();
				}
				else
				{
					ClimbLadder();
				}
			}
			else
			{
				JumpAndGravity();
				GroundedCheck();
				Move();

				if (CanClimb && _isNearLadder && _input.move.y > 0.1f)
				{
					StartClimbing();
				}
			}

			UpdateHeadBob();
		}

		private void LateUpdate()
		{
			CameraRotation();
		}

		private void GroundedCheck()
		{
			Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - GroundedOffset, transform.position.z);
			Grounded = Physics.CheckSphere(spherePosition, GroundedRadius, GroundLayers, QueryTriggerInteraction.Ignore);
		}

		private void CameraRotation()
		{
			if (_input.look.sqrMagnitude >= _threshold)
			{
				float deltaTimeMultiplier = IsCurrentDeviceMouse ? 1.0f : Time.deltaTime;
				
				_cinemachineTargetPitch += _input.look.y * RotationSpeed * deltaTimeMultiplier;
				_rotationVelocity = _input.look.x * RotationSpeed * deltaTimeMultiplier;

				_cinemachineTargetPitch = ClampAngle(_cinemachineTargetPitch, BottomClamp, TopClamp);

				transform.Rotate(Vector3.up * _rotationVelocity);
			}

			if (CinemachineCameraTarget != null)
			{
				CinemachineCameraTarget.transform.localRotation =
					Quaternion.Euler(_cinemachineTargetPitch, 0.0f, _headBobRoll);
			}
		}

		private void UpdateHeadBob()
		{
			if (CinemachineCameraTarget == null || _controller == null || _input == null) return;

			Vector3 horizontalVelocity = new Vector3(_controller.velocity.x, 0.0f, _controller.velocity.z);
			float horizontalSpeed = horizontalVelocity.magnitude;
			bool canBob = Grounded && !IsClimbing;
			float maxSpeed = Mathf.Max(_input.sprint ? SprintSpeed : MoveSpeed, 0.01f);
			float movementAmount = canBob && horizontalSpeed > 0.1f
				? Mathf.Clamp01(horizontalSpeed / maxSpeed)
				: 0.0f;
			Vector3 targetOffset = Vector3.zero;

			if (movementAmount > 0.0f)
			{
				float bobAmount = _input.sprint ? SprintBobAmount : WalkBobAmount;
				float strideLength = Mathf.Max(_input.sprint ? SprintBobStride : WalkBobStride, 0.1f);

				_headBobTimer = Mathf.Repeat(
					_headBobTimer + horizontalSpeed * Time.deltaTime * Mathf.PI * 2.0f / strideLength,
					Mathf.PI * 2.0f
				);
				targetOffset.y += Mathf.Sin(_headBobTimer) * bobAmount * movementAmount;
				targetOffset.x += Mathf.Cos(_headBobTimer) * bobAmount * 0.25f * movementAmount;
			}

			if (canBob)
			{
				_breathingTimer = Mathf.Repeat(
					_breathingTimer + Time.deltaTime * IdleBreathingSpeed,
					Mathf.PI * 2.0f
				);
				float idleAmount = 1.0f - movementAmount;
				targetOffset.y += Mathf.Sin(_breathingTimer) * IdleBreathingAmount * idleAmount;
				targetOffset.z += Mathf.Sin(_breathingTimer * 0.5f) * IdleBreathingAmount * 0.5f * idleAmount;
			}

			if (Grounded && !_wasGrounded)
			{
				float impact = Mathf.InverseLerp(2.0f, 9.0f, Mathf.Abs(_verticalVelocity));
				_landingBob = Mathf.Max(_landingBob, impact);
			}

			_landingBob *= Mathf.Exp(-Mathf.Max(LandingBobRecoverySpeed, 0.0f) * Time.deltaTime);
			targetOffset.y -= LandingBobAmount * _landingBob;
			float intensity = Mathf.Clamp01(HeadMotionIntensity);
			targetOffset *= intensity;
			_headBobRoll = Mathf.Lerp(
				_headBobRoll,
				-_input.move.x * HeadBobRollAmount * movementAmount * intensity,
				1.0f - Mathf.Exp(-Mathf.Max(HeadBobSmooth, 0.01f) * Time.deltaTime)
			);
			_wasGrounded = Grounded;

			float blend = 1.0f - Mathf.Exp(-Mathf.Max(HeadBobSmooth, 0.01f) * Time.deltaTime);
			CinemachineCameraTarget.transform.localPosition = Vector3.Lerp(
				CinemachineCameraTarget.transform.localPosition,
				_cameraTargetStartPosition + targetOffset,
				blend
			);
		}

		private void Move()
		{
			float targetSpeed = _input.sprint ? SprintSpeed : MoveSpeed;


			if (_input.move == Vector2.zero) targetSpeed = 0.0f;

			float currentHorizontalSpeed = new Vector3(_controller.velocity.x, 0.0f, _controller.velocity.z).magnitude;

			float speedOffset = 0.1f;
			float inputMagnitude = _input.analogMovement ? _input.move.magnitude : 1f;

			if (currentHorizontalSpeed < targetSpeed - speedOffset || currentHorizontalSpeed > targetSpeed + speedOffset)
			{
				_speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed * inputMagnitude, Time.deltaTime * SpeedChangeRate);

				_speed = Mathf.Round(_speed * 1000f) / 1000f;
			}
			else
			{
				_speed = targetSpeed;
			}

			Vector3 inputDirection = new Vector3(_input.move.x, 0.0f, _input.move.y).normalized;

			if (_input.move != Vector2.zero)
			{
				inputDirection = transform.right * _input.move.x + transform.forward * _input.move.y;
			}

			_controller.Move(inputDirection.normalized * (_speed * Time.deltaTime) + new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime);
		}

		private void JumpAndGravity()
		{
			if (Grounded)
			{
				_fallTimeoutDelta = FallTimeout;

				if (_verticalVelocity < 0.0f)
				{
					_verticalVelocity = -2f;
				}

				if (_input.jump && _jumpTimeoutDelta <= 0.0f)
				{
					_verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);
				}

				if (_jumpTimeoutDelta >= 0.0f)
				{
					_jumpTimeoutDelta -= Time.deltaTime;
				}
			}
			else
			{
				_jumpTimeoutDelta = JumpTimeout;

				if (_fallTimeoutDelta >= 0.0f)
				{
					_fallTimeoutDelta -= Time.deltaTime;
				}

				_input.jump = false;
			}

			if (_verticalVelocity < _terminalVelocity)
			{
				_verticalVelocity += Gravity * Time.deltaTime;
			}
		}

		private static float ClampAngle(float lfAngle, float lfMin, float lfMax)
		{
			if (lfAngle < -360f) lfAngle += 360f;
			if (lfAngle > 360f) lfAngle -= 360f;
			return Mathf.Clamp(lfAngle, lfMin, lfMax);
		}

		private void OnDrawGizmosSelected()
		{
			Color transparentGreen = new Color(0.0f, 1.0f, 0.0f, 0.35f);
			Color transparentRed = new Color(1.0f, 0.0f, 0.0f, 0.35f);

			if (Grounded) Gizmos.color = transparentGreen;
			else Gizmos.color = transparentRed;

			Gizmos.DrawSphere(new Vector3(transform.position.x, transform.position.y - GroundedOffset, transform.position.z), GroundedRadius);
		}

		private void StartClimbing()
		{
			IsClimbing = true;
			_verticalVelocity = 0f;
		}

		private void StopClimbing()
		{
			IsClimbing = false;
		}

		private void ClimbLadder()
		{
			if (_input.jump)
			{
				StopClimbing();
				_verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);
				_input.jump = false;
				return;
			}

			float camPitch = _mainCamera.transform.forward.y;
			float verticalDirection = (camPitch > -0.4f) ? 1f : -1f;

			Vector3 verticalMove = Vector3.up * (_input.move.y * verticalDirection);
			Vector3 lateralMove = transform.right * _input.move.x;

			Vector3 ladderMovement = (verticalMove + lateralMove).normalized * (ClimbSpeed * Time.deltaTime);

			_controller.Move(ladderMovement);

			if (Grounded && _input.move.y < 0)
			{
				StopClimbing();
			}
		}

		private void OnTriggerEnter(Collider other)
		{
			if (((1 << other.gameObject.layer) & ladderLayer) != 0)
			{
				_isNearLadder = true;
				_ladderTransform = other.transform;
			}
		}

		private void OnTriggerExit(Collider other)
		{
			if (((1 << other.gameObject.layer) & ladderLayer) != 0)
			{
				_isNearLadder = false;
				StopClimbing();
			}
		}
	}
}