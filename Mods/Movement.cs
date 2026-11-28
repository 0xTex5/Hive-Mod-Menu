using BepInEx;
using GorillaLocomotion;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using Valve.Newtonsoft.Json.Bson;
using static StupidTemplate.Menu.Main;
using HMM.Utilities;

namespace StupidTemplate.Mods
{
    public class Movement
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
            if (ControllerInputPoller.instance.rightControllerPrimaryButton)
            {
                GorillaTagger.Instance.rigidbody.linearVelocity = ControllerUtilities.GetTrueRightHand().forward * Settings.Movement.flySpeed;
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

        // i highkey dont know if ii ever fixed his platform code in the temp so heres the basic ahh platform code that i know works.
        private static GameObject CreatePlatformOnHand(Transform handTransform)
        {

            GameObject plat = GameObject.CreatePrimitive(PrimitiveType.Cube);
            //plat.transform.localScale = new Vector3(0.025f, 0.3f, 0.4f);
            plat.transform.localScale = new Vector3(100f, 0.3f, 100f);

            plat.transform.position = handTransform.position;
            plat.transform.rotation = Quaternion.Euler(0f, 0f, 0f);

            float h = (Time.frameCount / 180f) % 1f;
            plat.GetComponent<Renderer>().enabled = false;
            return plat;
        }

        public static void SpeedBoost()
        {
            float jspt = 10f;
            float jmpt = 1.1f;
            GTPlayer.Instance.maxJumpSpeed = jspt;

            GTPlayer.Instance.jumpMultiplier = jmpt;

        }

        private static GameObject leftplat;
        private static GameObject rightplat;

        public static void Platforms()
        {
            if (ControllerInputPoller.instance.leftGrab && leftplat == null)
            {
                leftplat = CreatePlatformOnHand(GorillaTagger.Instance.leftHandTransform);
            }

            if (ControllerInputPoller.instance.rightGrab && rightplat == null)
            {
                rightplat = CreatePlatformOnHand(GorillaTagger.Instance.rightHandTransform);
            }

            if (ControllerInputPoller.instance.rightGrabRelease && rightplat != null)
            {
                rightplat.Disable();
                rightplat = null;
            }

            if (!ControllerInputPoller.instance.leftGrabRelease || leftplat == null)
            {
                return;
            }
            leftplat.Disable();
            ;
            leftplat = null;
        }


        public static bool previousTeleportTrigger;
        public static void TeleportGun()
        {
            if (ControllerInputPoller.instance.rightGrab)
            {
                var GunData = RenderGun();
                GameObject NewPointer = GunData.NewPointer;
                NewPointer.name = "GunPointer"; // if you change the name of the pointer make sure change it in the gunlib fix as well

                if (ControllerInputPoller.TriggerFloat(XRNode.RightHand) > 0.5f && !previousTeleportTrigger)
                {
                    GTPlayer.Instance.TeleportTo(NewPointer.transform.position + Vector3.up, GTPlayer.Instance.transform.rotation);
                    GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
                }

                previousTeleportTrigger = ControllerInputPoller.TriggerFloat(XRNode.RightHand) > 0.5f;
            }
        }
    }
}
