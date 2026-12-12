using GorillaLocomotion;
using HMM.Extensions;
using HMM.Notifications;
using HMM.Utilities;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR;
using static HMM.HarmonyPatches;
using static HMM.Menu.Main;

namespace HMM.Mods
{
    public class Function
    {
        private static int PlatformLayer => LayerMask.NameToLayer("BuilderProp");
        private static readonly HashSet<string> clipOwners = new HashSet<string>();
        private static GTPlayer clipPlayer;
        private static LayerMask clipLayers;
        private static Collider clipBodyCollider;
        private static Collider clipHeadCollider;
        private static bool clipBodyWasTrigger;
        private static bool clipHeadWasTrigger;

        public static void UpdateClipColliders(bool enabled, string owner = "Noclip")
        {
            if (enabled)
            {
                clipOwners.Remove(owner);
                if (clipOwners.Count > 0 || clipPlayer == null) return;
                clipPlayer.locomotionEnabledLayers = clipLayers;
                if (clipBodyCollider != null) clipBodyCollider.isTrigger = clipBodyWasTrigger;
                if (clipHeadCollider != null) clipHeadCollider.isTrigger = clipHeadWasTrigger;
                clipPlayer = null;
                clipBodyCollider = null;
                clipHeadCollider = null;
                return;
            }

            clipOwners.Add(owner);
            if (clipPlayer != null || GTPlayer.Instance == null) return;
            clipPlayer = GTPlayer.Instance;
            clipLayers = clipPlayer.locomotionEnabledLayers;
            clipBodyCollider = clipPlayer.bodyCollider;
            clipHeadCollider = clipPlayer.headCollider;
            if (clipBodyCollider != null)
            {
                clipBodyWasTrigger = clipBodyCollider.isTrigger;
                clipBodyCollider.isTrigger = true;
            }
            if (clipHeadCollider != null)
            {
                clipHeadWasTrigger = clipHeadCollider.isTrigger;
                clipHeadCollider.isTrigger = true;
            }
            clipPlayer.locomotionEnabledLayers = 1 << PlatformLayer;
        }

        public static bool noclip;
        public static void Fly()
        {
            if (ControllerInputPoller.instance.rightControllerPrimaryButton && inModdedRoom)
            {
                GorillaTagger.Instance.rigidbody.linearVelocity = ControllerUtilities.GetTrueRightHand().forward * Settings.MovementSettings.flySpeed;
                if (!noclip)
                {
                    noclip = true;
                    UpdateClipColliders(false);
                }
            }
            else
            {
                if (noclip)
                {
                    noclip = false;
                    GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                    UpdateClipColliders(true);
                }
            }
        }


        private static GameObject CreatePlatformOnHand(Transform handTransform)
        {

            GameObject plat = GameObject.CreatePrimitive(PrimitiveType.Cube);
            //plat.transform.localScale = new Vector3(0.025f, 0.3f, 0.4f);
            plat.transform.localScale = new Vector3(100f, 0.3f, 100f);

            plat.transform.position = handTransform.position;
            plat.transform.rotation = Quaternion.Euler(0f, 0f, 0f);

            float h = Time.frameCount / 180f % 1f;
            plat.GetComponent<Renderer>().enabled = false;
            return plat;
        }

        private static float jspt = 9f;
        private static float jmpt = 1.4f;
        private static bool lastLeftGrab = false;
        private static bool lastRightGrab = false;
        public static void SpeedBoost()
        {
            if (inModdedRoom)
            {
                bool leftGrab = (ControllerInputPoller.instance.leftGrab && ControllerInputPoller.instance.rightControllerPrimaryButton);
                bool rightGrab = (ControllerInputPoller.instance.rightGrab && ControllerInputPoller.instance.rightControllerPrimaryButton);

                if (!leftGrab && lastLeftGrab)
                {
                    if (jspt <= 1f)
                    {
                        jspt = 1f;
                    }
                    else
                    {
                        jspt = jspt - 1f;
                        NotifiLib.ClearAllNotifications();
                        NotifiLib.SendNotification("Speed: " + jspt);
                    }

                }

                if (!rightGrab && lastRightGrab)
                {
                    jspt = jspt + 1f;
                    NotifiLib.ClearAllNotifications();
                    NotifiLib.SendNotification("Speed: " + jspt);
                }


                GTPlayer.Instance.maxJumpSpeed = jspt;
                GTPlayer.Instance.jumpMultiplier = jmpt + (jspt - 6.5f) * 0.1f;

                lastLeftGrab = leftGrab;
                lastRightGrab = rightGrab;
            }
        }

        private static GameObject rightplat;

        public static void Platforms()
        {
            if (ControllerInputPoller.instance.rightGrab && rightplat == null && inModdedRoom)
            {
                rightplat = CreatePlatformOnHand(GorillaTagger.Instance.rightHandTransform);
            }

            if (ControllerInputPoller.instance.rightGrabRelease && rightplat != null)
            {
                rightplat.Disable();
                rightplat = null;
            }
        }


        public static bool previousTeleportTrigger;
        public static void TeleportGun()
        {
            if (ControllerInputPoller.instance.rightGrab && ControllerInputPoller.instance.leftControllerPrimaryButton && inModdedRoom)
            {
                var GunData = RenderGun();
                GameObject NewPointer = GunData.NewPointer;
                NewPointer.name = "GunPointer";

                if (ControllerInputPoller.TriggerFloat(XRNode.RightHand) > 0.5f && !previousTeleportTrigger)
                {
                    GTPlayer.Instance.TeleportTo(NewPointer.transform.position + Vector3.up, GTPlayer.Instance.transform.rotation);
                    GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                }

                previousTeleportTrigger = ControllerInputPoller.TriggerFloat(XRNode.RightHand) > 0.5f;
            }
        }

        public static readonly Vector3[] lastLeft = { Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero };
        public static readonly Vector3[] lastRight = { Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero };
        public static void OnePunchMan()
        {
            int index = -1;
            foreach (var vrrig in VRRigExtensions.ActiveRigs.Where(vrrig => !vrrig.isLocal))
            {
                index++;
                Vector3 localBodyPos = VRRig.LocalRig.bodyTransform.position;

                HandlePunch(vrrig.rightHandTransform, ref lastRight[index], localBodyPos);
                HandlePunch(vrrig.leftHandTransform, ref lastLeft[index], localBodyPos);

                static void HandlePunch(Transform handTransform, ref Vector3 lastPos, Vector3 localBodyPos)
                {
                    Vector3 handPos = handTransform.position;
                    float distance = Vector3.Distance(handPos, localBodyPos);

                    if (distance < 0.25f)
                    {
                        Application.Quit();
                    }

                    lastPos = handPos;
                }
            }
        }

        public static void RandomGravity()
        {
            if (inModdedRoom)
            {
                GorillaTagger.Instance.rigidbody.AddForce((Random.Range(-10, 10) * Physics.gravity), ForceMode.Acceleration);
            }
        }

    }
}
