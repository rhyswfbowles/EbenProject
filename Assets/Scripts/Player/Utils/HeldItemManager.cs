using UnityEngine;

namespace RedLadyGames.Player
{
    public class HeldItemManager : MonoBehaviour
    {
        public int itemsHeld = 0;
        public readonly int maxAllowedItemsHeld = 1;

        public void OnTransformChildrenChanged()
        {
            Debug.Log("Item Added");
            itemsHeld = transform.childCount;
        }

        public void AttemptToAddItemToHand(GameObject itemToAdd, Vector3 heldAngles)
        {
            if(itemsHeld > maxAllowedItemsHeld)
            {
                return;
            }

            itemToAdd.transform.SetParent(gameObject.transform);
            itemToAdd.transform.localPosition = Vector3.zero;
            itemToAdd.transform.localEulerAngles = heldAngles;
            itemToAdd.GetComponent<Collider>().enabled = false;
            itemToAdd.layer = LayerMask.NameToLayer("HeldItem");
        }
    }
}
