using RedLadyGames.Interactions;
using RedLadyGames.Utils;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace RedLadyGames.Player
{
    public static class OverlayCameraUtils
    {
        public static Camera AddOverlayCamera(Camera cameraToAddTo, string name)
        {
            // This is here incase youu find code easier to read and understand the changes in effect.
            // This just checks we don't already have that camera present to avoid adding an extra
            if (GameObject.Find(name) == null)
            {
                // Add the held item camera
                Camera overlayCamera = new GameObject().AddComponent<Camera>();
                overlayCamera.transform.SetParent(cameraToAddTo.transform);
                overlayCamera.name = name;
                overlayCamera.tag = "OverlayCamera";
                overlayCamera.gameObject.layer = LayerMask.NameToLayer("HeldItem");

                // Set the culling mask to only be the held item layer
                overlayCamera.cullingMask = 0;
                overlayCamera.cullingMask = LayerUtils.AddLayerToList(overlayCamera.cullingMask, "HeldItem");

                UniversalAdditionalCameraData heldItemCameraData = overlayCamera.GetUniversalAdditionalCameraData();
                heldItemCameraData.renderType = CameraRenderType.Overlay;

                // Get the camera data
                UniversalAdditionalCameraData mainCameraData = cameraToAddTo.GetUniversalAdditionalCameraData();
                mainCameraData.cameraStack.Add(overlayCamera);

                return overlayCamera;
            }
            return null;
        }

        public static void RemoveOverlayCamera(Camera cameraToRemoveFrom, string name)
        {
                GameObject cameraToRemoveGO = GameObject.Find(name);
                Camera cameraToRemove = cameraToRemoveGO.GetComponent<Camera>();

                if(cameraToRemoveGO == null || cameraToRemove == null)
                {
                    return;
                }

                // Get the camera data
                UniversalAdditionalCameraData mainCameraData = cameraToRemoveFrom.GetUniversalAdditionalCameraData();
                mainCameraData.cameraStack.Remove(cameraToRemove);

                GameObject.Destroy(cameraToRemoveGO);
        }
    }
}
