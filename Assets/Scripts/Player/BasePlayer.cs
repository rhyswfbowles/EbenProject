using RedLadyGames.Interactions;
using UnityEngine;

namespace RedLadyGames.Player
{
    public class BasePlayer : MonoBehaviour
    {
        public HeldItemManager heldItemManager;

        // The reference to our Dialog Manager so we can add messages and hide it
        private DialogBoxManager _dialogBoxManager;

        private void Awake()
        {
            // Add the dialogbox component to the player automatically
            _dialogBoxManager = gameObject.AddComponent<DialogBoxManager>();
            // Find the HeldItem GameObject so we can use its functions
            heldItemManager = FindAnyObjectByType<HeldItemManager>();
        }


        public void ShowPrompt(string message)
        {
            // Show the message on screen using our DialogManager
            _dialogBoxManager.SetDialogMessage(new GUIContent(message));
            _dialogBoxManager.ShowDialogBox(true);
        }

        public void HidePrompt()
        {
            // Hide the message
            _dialogBoxManager.SetDialogMessage(new GUIContent(""));
            _dialogBoxManager.ShowDialogBox(false);
        }

        public void AttemptToAddItemToHand(GameObject itemToAdd, Vector3 heldAngles)
        {   
            // Call the heldItemManager script which handles all things to do with holding items
            heldItemManager.AttemptToAddItemToHand(itemToAdd, heldAngles);
        }
    }
}
