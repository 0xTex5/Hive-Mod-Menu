/*
 * Poison Menu  Extensions/VRRigExtensions.cs
 * A community driven mod menu for Gorilla Tag with over 1000+ mods
 *
 * Copyright (C) 2026  Poison Software
 * https://github.com/heycanihavethis/Poison
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program.  If not, see <https://www.gnu.org/licenses/>.
 */

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HMM.Extensions
{
    public static class VRRigExtensions
    {
        public static bool IsLeftHandGrabbable(this VRRig rig) =>
            rig != null && rig.leftHandLink.CanBeGrabbed();

        public static bool IsRightHandGrabbable(this VRRig rig) =>
           rig != null && rig.rightHandLink.CanBeGrabbed();

        public static bool IsHoldingLeftIndex(this VRRig rig) =>
            rig != null && rig.leftIndex.calcT > 0.8f;

        public static bool IsHoldingRightIndex(this VRRig rig) =>
              rig != null && rig.rightIndex.calcT > 0.8f;

        public static bool IsHoldingLeftGrip(this VRRig rig) =>
            rig != null && rig.leftMiddle.calcT > 0.8f;

        public static bool IsHoldingRightGrip(this VRRig rig) =>
           rig != null && rig.rightMiddle.calcT > 0.8f;

        public static float GetRecorderLoudness(this VRRig rig)
        {
            GorillaSpeakerLoudness recorder = rig.GetComponent<GorillaSpeakerLoudness>();
            if (recorder != null)
                return recorder.Loudness * 3f;
            return 0f;
        }
        public static bool IsBeingTouched(this VRRig rig, VRRig otherRig = null, float distance = 0.35f)
        {
            if (rig == null) return false;
            VRRig targetRig = otherRig ?? VRRig.LocalRig;
            return rig.Distance(targetRig.leftHand.rigTarget.position) <= distance || rig.Distance(targetRig.rightHand.rigTarget.position) <= distance;
        }

        public static bool IsNear(this VRRig rig, VRRig otherRig = null, float distance = 3f)
        {
            if (rig == null) return false;
            VRRig targetRig = otherRig ?? VRRig.LocalRig;
            return rig.Distance(targetRig.transform.position) <= distance;
        }

        public static bool IsTouchingMe(this VRRig rig, float distance = 0.35f)
        {
            if (rig == null) return false;
            return rig.Distance(VRRig.LocalRig.leftHand.rigTarget.position) <= distance || rig.Distance(VRRig.LocalRig.rightHand.rigTarget.position) <= distance;
        }

        public enum PlatformType
        {
            Steam,
            Quest,
            Rift,
            PC,
            Unknown
        }

        public static bool Active(this VRRig rig) =>
            rig != null && ActiveRigs.Contains(rig);

        public static float Distance(this VRRig rig, Vector3 position) =>
            Vector3.Distance(rig.transform.position, position);

        public static float Distance(this VRRig rig, VRRig otherRig) =>
            rig.Distance(otherRig.transform.position);

        public static float Distance(this VRRig rig) =>
            rig.Distance(GorillaTagger.Instance.bodyCollider.transform.position);

        public static VRRig GetClosest(this VRRig rig) =>
            ActiveRigs.Where(targetRig => targetRig != null && targetRig != rig)
                                         .OrderBy(rig.Distance)
                                         .FirstOrDefault();

        public static ProjectileWeapon GetSlingshot(this VRRig rig) =>
            rig.projectileWeapon;

        private static readonly List<VRRig> _rigs = new List<VRRig>();
        private static int _lastFrame = -1;
        private static readonly object _lock = new object(); // just in case we aren't on unity's thread
        public static List<VRRig> ActiveRigs
        {
            get
            {
                int frame = Time.frameCount;
                if (frame == _lastFrame)
                    return _rigs;

                lock (_lock)
                {
                    if (frame == _lastFrame)
                        return _rigs;

                    _lastFrame = frame;
                    _rigs.Clear();

                    foreach (var rig in VRRigCache.ActiveRigs)
                    {
                        if (rig != null)
                            _rigs.Add(rig);
                    }

                }

                return _rigs;
            }
        }
    }
}
