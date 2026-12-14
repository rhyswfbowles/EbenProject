using System;
using UnityEngine;

namespace RedLadyGames.Player
{
    public class HeldItemManager : MonoBehaviour
    {
        // How many items held (starting number)
        public int itemsHeld = 0;
        // The maximum items youre allowed to pickup at 1 time
        [SerializeField] public readonly int maxAllowedItemsHeld = 1;

        public void AttemptToAddItemToHand(GameObject itemToAdd, Vector3 heldAngles)
        {
            Debug.Log(itemsHeld);
            Debug.Log(maxAllowedItemsHeld);
            // If more items than allowed, exit without adding
            if(itemsHeld >= maxAllowedItemsHeld)
            {
                return;
            }

            // Increase amount of items held by 1
            itemsHeld++;

            // Reparent to the HeldItem GameObject
            itemToAdd.transform.SetParent(gameObject.transform);
            // Reset all the transforms for it goes where our HeldItem GameObject is (Easier for controlling)
            itemToAdd.transform.localPosition = Vector3.zero;
            // Set the rotation we passed through
            itemToAdd.transform.localEulerAngles = heldAngles;
            // Set the collider to off so we don't hit the floor
            itemToAdd.GetComponent<Collider>().enabled = false;
            // Set the layer to the HeldItem layer which sits over the main camera
            itemToAdd.layer = LayerMask.NameToLayer("HeldItem");
        }
    }
}
