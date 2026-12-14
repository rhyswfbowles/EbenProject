using UnityEngine;

namespace RedLadyGames.Player
{
    public class BasePlayer : MonoBehaviour
    {
        public HeldItemManager heldItemManager;
        public void Start()
        {
            heldItemManager = FindAnyObjectByType<HeldItemManager>();
        }

        public void AddItemToHand(GameObject itemToAdd, Vector3 heldAngles)
        {   Debug.Log("Add item to hand");
            heldItemManager.AttemptToAddItemToHand(itemToAdd, heldAngles);
        }
    }
}
