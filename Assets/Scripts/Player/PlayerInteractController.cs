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
            // Enable the interaction input action when this script loads
            interactionInput.action.Enable();
            // When we press this button, it will run the function we linked here
            interactionInput.action.performed += OnInteract;
        }

        private void OnDisable()
        {
            // Disable the interaction input action when this script unloads
            interactionInput.action.Disable();
            // We will unregister this function as something that gets called when this input is pressed
            interactionInput.action.performed -= OnInteract;
        }

        private void Update()
        {
            // Every update (Frame) we run the raycast to check what we're looking at
            CastInteractionRay();
        }

        public void OnInteract(InputAction.CallbackContext context)
        {   
            // If we hit something, then send the "TriggerInteraction" function call to that item.
            if(_currentHit)
            {
                _currentHit.SendMessage("TriggerInteraction", SendMessageOptions.DontRequireReceiver);
            }
        }

        public void CastInteractionRay()
        {
            RaycastHit raycastHit;
            // Set where the raycast will come from
            // Screen width half and screen height half is centre
            
            Ray ray = _playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
            // Debug draw ray so i can see it in the editor
            Debug.DrawRay(ray.origin, ray.direction * _playerInteractionDistance, Color.magenta);
            // Perform the raycast and run code when its projected
            if(Physics.Raycast(ray, out raycastHit, _playerInteractionDistance))
            {
                // Assign the current hit item so we can check it's tag (Would be better checking by the existance of the BaseInteractable)
                _currentHit = raycastHit.collider.gameObject;
                // Check tag
                if(_currentHit.CompareTag("Interactable"))
                {
                    // Send a message to that GameObject to run the function "OnPlayerLook"
                    _currentHit.SendMessage("OnPlayerLook", SendMessageOptions.DontRequireReceiver);
                }
            } else {
                // If it hits nothing, then set _currentHit to null, ready for the next item
                _currentHit = null;
            }

            // Check if the item we are looking at is the same as the one before, if it isn't then we can run the code to say we've stopped looking
            if(_previousHit != null && _previousHit != _currentHit)
            {
                _previousHit.SendMessage("OnPlayerLookExit", SendMessageOptions.DontRequireReceiver);
            }
            // Assign our current looked at item to the previous so when the check runs again it doesn't think we're still on the old item
            _previousHit = _currentHit;
        }
    }
}
