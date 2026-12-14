using RedLadyGames.Player;
using UnityEngine;

namespace RedLadyGames.Interactions
{
    public class InteractablePainting : BaseInteractable
    {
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
            _basePlayer.AddItemToHand(gameObject, new Vector3(90, 0, -90));
        }
    }

}
