using UnityEngine;

namespace RedLadyGames.Utils
{
    public static class LayerUtils
    {
        public static int RemoveLayerFromList(int oldMask, string layerName)
        {
            int layerId = LayerMask.NameToLayer(layerName);
            return oldMask & ~(1 << layerId);
        }

        public static int RemoveLayerFromList(int oldMask, int layerId) {
            return oldMask & ~(1 << layerId);
        }

        public static int AddLayerToList(int oldMask, int layerId)
        {
            return oldMask | (1 << 9);
        }

        public static int AddLayerToList(int oldMask, string layerName)
        {
            int layerId = LayerMask.NameToLayer(layerName);
            return oldMask | (1 << layerId);
        }
    }   
}
