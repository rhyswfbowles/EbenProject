using UnityEngine;
using UnityEngine.InputSystem;

namespace RedLadyGames.Player {
	public class PlayerCameraController : MonoBehaviour {
		public InputActionReference lookActionReference;
		private Vector2 _lookInput;
		private const float SensitivityX = 30f;
		private const float SensitivityY = 30f;
		private GameObject _player;

		private float _rotationX;
		private float _rotationY;

		private void Start()
		{
			_player = gameObject.transform.parent.gameObject;
			enabled = false;
			Invoke(nameof(EnableInput), 0.5f);
		}

		private void Update()
		{
			CameraController();
		}

		private void EnableInput()
		{
			enabled = true;
		}

		private void CameraController()
		{
			_lookInput = lookActionReference.action.ReadValue<Vector2>();

			_rotationX -= _lookInput.y * SensitivityY * Time.deltaTime;;
			_rotationX = Mathf.Clamp(_rotationX, -80f, 80f);

			transform.localRotation = Quaternion.Euler(_rotationX, 0, 0);
			_player.transform.Rotate(Vector3.up * _lookInput.x * SensitivityX * Time.deltaTime);
		}
	}
}