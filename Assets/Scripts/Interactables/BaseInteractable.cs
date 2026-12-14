using RedLadyGames.Player;
using UnityEngine;

namespace RedLadyGames.Interactions
{
    public class BaseInteractable : MonoBehaviour
    {

        protected BasePlayer _basePlayer;

        private DialogBoxManager _dialogBoxManager;

        private void Awake()
        {
            _dialogBoxManager = gameObject.AddComponent<DialogBoxManager>();
        }

        private void Start()
        {
            _basePlayer = GameManager.Player;
            Debug.Log("Player: " + _basePlayer);
        }

        protected virtual void OnPlayerLook()
        {
            
            _dialogBoxManager.SetDialogMessage(new GUIContent("Press E to interact"));
            _dialogBoxManager.ShowDialogBox(true);
        }

        protected virtual void OnPlayerLookExit()
        {
            _dialogBoxManager.SetDialogMessage(new GUIContent(""));
            _dialogBoxManager.ShowDialogBox(false);
        }

        protected virtual void TriggerInteraction()
        {
            Debug.Log("Interact triggered");
        }
    }

}
