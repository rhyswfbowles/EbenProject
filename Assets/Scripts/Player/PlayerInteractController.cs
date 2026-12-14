using UnityEngine;
using UnityEngine.InputSystem;

namespace RedLadyGames.Player
{
    public class PlayerInteractController : MonoBehaviour
    {
        public InputActionReference interactionInput;

        [SerializeField] private Camera _playerCamera;
        private GameObject _currentHit;
        private GameObject _previousHit;
        private readonly float _playerInteractionDistance = 2f;

        private void OnEnable()
        {
            interactionInput.action.Enable();
            interactionInput.action.performed += OnInteract;
        }

        private void OnDisable()
        {
            interactionInput.action.Disable();
            interactionInput.action.performed -= OnInteract;
        }

        private void Update()
        {
            CastInteractionRay();
        }

        public void OnInteract(InputAction.CallbackContext context)
        {   Debug.Log("Interact");
            Debug.Log(_currentHit);
            if(_currentHit)
            {
                _currentHit.SendMessage("TriggerInteraction", SendMessageOptions.DontRequireReceiver);
            }
        }

        public void CastInteractionRay()
        {
            RaycastHit raycastHit;
            Ray ray = _playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
            Debug.DrawRay(ray.origin, ray.direction * _playerInteractionDistance, Color.magenta);
            if(Physics.Raycast(ray, out raycastHit, _playerInteractionDistance))
            {
                _currentHit = raycastHit.collider.gameObject;

                if(_currentHit.CompareTag("Interactable"))
                {
                    _currentHit.SendMessage("OnPlayerLook", SendMessageOptions.DontRequireReceiver);
                }
            } else
            {
                _currentHit = null;
            }

            if(_previousHit != null && _previousHit != _currentHit)
            {
                _previousHit.SendMessage("OnPlayerLookExit", SendMessageOptions.DontRequireReceiver);
            }

            _previousHit = _currentHit;
        }
    }
}
