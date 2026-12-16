using RedLadyGames.Utils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace RedLadyGames.Player {
	public class PlayerCameraController : MonoBehaviour {
        // The unity look input for mouse movement
		public InputActionReference lookActionReference;
        // The current vector/transform for what we're looking at right now
		private Vector2 _lookInput;
        // Sensitivity 
		private const float SensitivityX = 30f;
		private const float SensitivityY = 30f;

        private Camera mainCamera;
        private Camera heldItemCamera;

		private float _rotationX;

        private void Start()
        {
			enabled = false;
			Invoke(nameof(EnableInput), 0.5f);

            LayerMask heldItemLayer = LayerMask.NameToLayer("HeldItem");

            mainCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
            // remove the held item layer from the main camera
            mainCamera.cullingMask = LayerUtils.RemoveLayerFromList(mainCamera.cullingMask, "HeldItem");

  
            OverlayCameraUtils.AddOverlayCamera(mainCamera, "HandHeldCamera");

        }

        // Movement code, ignore below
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
			GameManager.Player.transform.Rotate(Vector3.up * _lookInput.x * SensitivityX * Time.deltaTime);
		}
	}
}
