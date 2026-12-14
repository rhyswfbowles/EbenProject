using System;
using RedLadyGames;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RedLadyGames.Player {
	public class PlayerMovementController : MonoBehaviour {
		// Movement code, ignore below



		
		public float maxVelocity = 10f;
		[Tooltip("Seconds to go from standing still to max velocity. 0 = instant.")]
		public float timeToMaxSpeed = 0.1f;
		[Tooltip("Seconds to go from max velocity to standing still after input is released. 0 = instant.")]
		public float timeToStop = 0.05f;
		public InputActionReference moveActionReference;
		private Vector2 _moveInput;
		private Rigidbody _rb;


		private void Start()
		{
			_rb = GetComponent<Rigidbody>();
			_rb.freezeRotation = true;
		}

		private void Update()
		{
			MovementInput();
		}

		private void FixedUpdate()
		{
			MovePlayer();
		}

		private void MovementInput()
		{
			_moveInput = moveActionReference.action.ReadValue<Vector2>();
		}

		private void MovePlayer()
		{
			// The horizontal velocity we want right now. It is zero when nothing is held.
			Vector3 direction = transform.forward * _moveInput.y + transform.right * _moveInput.x;
			Vector3 targetVelocity = Vector3.ClampMagnitude(direction, 1f) * maxVelocity;

			Vector3 velocity = _rb.linearVelocity;
			Vector3 flatVelocity = new Vector3(velocity.x, 0f, velocity.z);

			// Step towards it: speed up while input is held, brake when it is released.
			float seconds = _moveInput == Vector2.zero ? timeToStop : timeToMaxSpeed;
			float maxChange = maxVelocity * Time.fixedDeltaTime / Mathf.Max(seconds, Time.fixedDeltaTime);
			flatVelocity = Vector3.MoveTowards(flatVelocity, targetVelocity, maxChange);

			// Leave Y alone so gravity and jumping keep working.
			_rb.linearVelocity = new Vector3(flatVelocity.x, velocity.y, flatVelocity.z);
		}
	}
}