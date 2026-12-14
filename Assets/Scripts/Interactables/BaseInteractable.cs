using RedLadyGames.Player;
using UnityEngine;

namespace RedLadyGames.Interactions
{
    public class BaseInteractable : MonoBehaviour
    {
        // This is something called inheritance.
        // It allows us to define a set of "Base" rules which we can then make another class which inherits them
        // It means we can have "Generic" things happen and then specific things but gives us a single place to update the code for that

        protected virtual void OnPlayerLook()
        {
            
            GameManager.Player.ShowPrompt("Press E to interact");
        }

        protected virtual void OnPlayerLookExit()
        {
            GameManager.Player.HidePrompt();
        }

        protected virtual void TriggerInteraction()
        {
            // This is where could apply global rules for all interactable items before then calls the specific script for them
        }
    }

}
