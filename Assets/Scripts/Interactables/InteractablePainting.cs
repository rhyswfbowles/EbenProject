using RedLadyGames.Player;
using UnityEngine;

namespace RedLadyGames.Interactions
{
    public class InteractablePainting : BaseInteractable
    {

        // This is a class which inherits from the BaseInteractable class.
        // If you look at that and this, you will see we have the same functions there
        // Anything we add there can be run before these by calling base.FunctionName()
        // This is where you would add stuff specific to the Painting for instance
        // E.g you hold it, but for other stuff you might just want to click and it explodes
        // that would be another inherited class like this

        protected override void OnPlayerLook()
        {
            base.OnPlayerLook();
        }

        protected override void OnPlayerLookExit()
        {
            base.OnPlayerLookExit();
        }


        protected override void TriggerInteraction()
        {
            base.TriggerInteraction();
            GameManager.Player.AttemptToAddItemToHand(gameObject, new Vector3(90, 0, -90));
        }
    }

}
